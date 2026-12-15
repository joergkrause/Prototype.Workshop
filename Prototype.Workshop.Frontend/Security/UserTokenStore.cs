using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;

namespace Prototype.Workshop.Frontend.Security;

public sealed record UserTokens(
  string AccessToken,
  string? RefreshToken,
  string? IdToken,
  DateTimeOffset AccessTokenExpiresAt)
{
  /// <summary>
  /// Creates tokens from a token endpoint response. On refresh, values missing from the
  /// response (refresh/id token) are taken from <paramref name="previous"/>.
  /// </summary>
  public static UserTokens FromResponse(OpenIdConnectMessage response, UserTokens? previous = null)
  {
    if (string.IsNullOrEmpty(response.AccessToken))
    {
      throw new InvalidOperationException("The token response does not contain an access token.");
    }

    var expiresIn = int.TryParse(response.ExpiresIn, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds)
      ? seconds
      : 0;

    return new UserTokens(
      response.AccessToken,
      string.IsNullOrEmpty(response.RefreshToken) ? previous?.RefreshToken : response.RefreshToken,
      string.IsNullOrEmpty(response.IdToken) ? previous?.IdToken : response.IdToken,
      DateTimeOffset.UtcNow.AddSeconds(expiresIn));
  }

  /// <summary>Lifetime of the refresh token (Keycloak: <c>refresh_expires_in</c>; 0 means no expiry).</summary>
  public static TimeSpan? GetSessionLifetime(OpenIdConnectMessage response) =>
    int.TryParse(response.GetParameter("refresh_expires_in"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds)
      && seconds > 0
        ? TimeSpan.FromSeconds(seconds)
        : null;
}

/// <summary>
/// Server-side store for user tokens, keyed by a random session id kept in the auth cookie.
/// Tokens never reach the browser.
/// </summary>
public interface IUserTokenStore
{
  Task<UserTokens?> GetAsync(string sessionId, CancellationToken cancellationToken = default);

  Task SetAsync(string sessionId, UserTokens tokens, TimeSpan lifetime, CancellationToken cancellationToken = default);

  Task RemoveAsync(string sessionId, CancellationToken cancellationToken = default);
}

/// <summary>
/// <see cref="IUserTokenStore"/> on top of <see cref="IDistributedCache"/>. The backing cache
/// (in-memory or Redis) is selected via <see cref="TokenCacheOptions.Provider"/>.
/// Entries are encrypted with ASP.NET Core Data Protection.
/// </summary>
public sealed class DistributedUserTokenStore(
  IDistributedCache cache,
  IDataProtectionProvider dataProtectionProvider) : IUserTokenStore
{
  private const string KeyPrefix = "user-tokens:";

  private readonly IDataProtector _protector =
    dataProtectionProvider.CreateProtector("Prototype.Workshop.Frontend.UserTokens.v1");

  public async Task<UserTokens?> GetAsync(string sessionId, CancellationToken cancellationToken = default)
  {
    var payload = await cache.GetAsync(KeyPrefix + sessionId, cancellationToken);
    if (payload is null)
    {
      return null;
    }

    try
    {
      return JsonSerializer.Deserialize<UserTokens>(_protector.Unprotect(payload));
    }
    catch (CryptographicException)
    {
      // Data protection keys changed (e.g. rotated or lost) - the entry can no longer be used.
      await cache.RemoveAsync(KeyPrefix + sessionId, cancellationToken);
      return null;
    }
  }

  public Task SetAsync(string sessionId, UserTokens tokens, TimeSpan lifetime, CancellationToken cancellationToken = default)
  {
    var payload = _protector.Protect(JsonSerializer.SerializeToUtf8Bytes(tokens));

    return cache.SetAsync(
      KeyPrefix + sessionId,
      payload,
      new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = lifetime },
      cancellationToken);
  }

  public Task RemoveAsync(string sessionId, CancellationToken cancellationToken = default) =>
    cache.RemoveAsync(KeyPrefix + sessionId, cancellationToken);
}
