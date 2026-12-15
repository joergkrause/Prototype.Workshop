using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Prototype.Workshop.Frontend.Components.Security;
using System.Security.Claims;

namespace Prototype.Workshop.Frontend.Security;

/// <summary>
/// Returns the current user's access token from the server-side token store and refreshes it
/// via the refresh token grant shortly before it expires.
/// The user is resolved through <see cref="AuthenticationStateProvider"/>, which works inside
/// interactive Blazor circuits where <c>HttpContext</c> is not available.
/// </summary>
public sealed class UserAccessTokenProvider(
  AuthenticationStateProvider authenticationStateProvider,
  IHttpContextAccessor httpContextAccessor,
  IUserTokenStore tokenStore,
  IOptionsMonitor<OpenIdConnectOptions> oidcOptions,
  IOptions<TokenCacheOptions> cacheOptions,
  ILogger<UserAccessTokenProvider> logger) : IUserAccessTokenProvider
{
  private const string InvalidGrantError = "invalid_grant";

  // Striped locks serialize refreshes per session without growing unbounded.
  // Across multiple instances (Redis), a concurrent refresh is harmless as long as
  // "Revoke Refresh Token" is disabled in Keycloak.
  private static readonly SemaphoreSlim[] RefreshLocks =
    Enumerable.Range(0, 64).Select(_ => new SemaphoreSlim(1, 1)).ToArray();

  public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
  {
    var user = await GetCurrentUserAsync();
    var sessionId = user?.FindFirstValue(TokenSessionDefaults.SessionIdClaimType);

    if (user?.Identity?.IsAuthenticated != true || string.IsNullOrEmpty(sessionId))
    {
      throw new AccessTokenUnavailableException("The user is not authenticated.");
    }

    var gate = RefreshLocks[(StringComparer.Ordinal.GetHashCode(sessionId) & int.MaxValue) % RefreshLocks.Length];
    await gate.WaitAsync(cancellationToken);
    try
    {
      var tokens = await tokenStore.GetAsync(sessionId, cancellationToken)
        ?? throw new AccessTokenUnavailableException("The token session has expired. A new login is required.");

      if (tokens.AccessTokenExpiresAt > DateTimeOffset.UtcNow.Add(cacheOptions.Value.RefreshBeforeExpiry))
      {
        return tokens.AccessToken;
      }

      if (string.IsNullOrEmpty(tokens.RefreshToken))
      {
        await tokenStore.RemoveAsync(sessionId, cancellationToken);
        throw new AccessTokenUnavailableException("The access token expired and no refresh token is available.");
      }

      var response = await RefreshAsync(tokens.RefreshToken, cancellationToken);
      if (response is null)
      {
        await tokenStore.RemoveAsync(sessionId, cancellationToken);
        throw new AccessTokenUnavailableException("The refresh token was rejected. A new login is required.");
      }

      var refreshed = UserTokens.FromResponse(response, tokens);
      await tokenStore.SetAsync(
        sessionId,
        refreshed,
        UserTokens.GetSessionLifetime(response) ?? cacheOptions.Value.DefaultSessionLifetime,
        cancellationToken);

      logger.LogDebug("Access token refreshed, valid until {ExpiresAt}.", refreshed.AccessTokenExpiresAt);
      return refreshed.AccessToken;
    }
    finally
    {
      gate.Release();
    }
  }

  /// <returns>The token response, or <c>null</c> if the refresh token is no longer valid.</returns>
  private async Task<OpenIdConnectMessage?> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
  {
    var options = oidcOptions.Get(OpenIdConnectDefaults.AuthenticationScheme);
    var configuration = options.Configuration
      ?? await options.ConfigurationManager!.GetConfigurationAsync(cancellationToken);

    using var request = new HttpRequestMessage(HttpMethod.Post, configuration.TokenEndpoint)
    {
      Content = new FormUrlEncodedContent(new Dictionary<string, string>
      {
        [OpenIdConnectParameterNames.GrantType] = OpenIdConnectGrantTypes.RefreshToken,
        [OpenIdConnectParameterNames.RefreshToken] = refreshToken,
        [OpenIdConnectParameterNames.ClientId] = options.ClientId!,
        [OpenIdConnectParameterNames.ClientSecret] = options.ClientSecret!
      })
    };

    HttpResponseMessage response;
    try
    {
      response = await options.Backchannel.SendAsync(request, cancellationToken);
    }
    catch (HttpRequestException ex)
    {
      throw new AccessTokenUnavailableException("The identity provider is not reachable.", ex);
    }

    using (response)
    {
      var message = ParseTokenResponse(await response.Content.ReadAsStringAsync(cancellationToken));

      if (response.IsSuccessStatusCode && string.IsNullOrEmpty(message.Error))
      {
        return message;
      }

      logger.LogWarning("Token refresh failed: {StatusCode} {Error} {Description}",
        (int)response.StatusCode, message.Error, message.ErrorDescription);

      // invalid_grant: refresh token expired/revoked or SSO session ended.
      if (message.Error == InvalidGrantError)
      {
        return null;
      }

      throw new AccessTokenUnavailableException($"Token refresh failed: {message.Error ?? response.StatusCode.ToString()}");
    }
  }

  private static OpenIdConnectMessage ParseTokenResponse(string body)
  {
    try
    {
      return new OpenIdConnectMessage(body);
    }
    catch (Exception ex) when (ex is ArgumentException or System.Text.Json.JsonException)
    {
      return new OpenIdConnectMessage();
    }
  }

  private async Task<ClaimsPrincipal?> GetCurrentUserAsync()
  {
    try
    {
      return (await authenticationStateProvider.GetAuthenticationStateAsync()).User;
    }
    catch (InvalidOperationException)
    {
      // Outside of Blazor rendering (e.g. minimal API endpoints) the provider is not initialized.
      return httpContextAccessor.HttpContext?.User;
    }
  }
}
