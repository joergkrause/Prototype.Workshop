using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Prototype.Workshop.Frontend.Security;

public static class TokenSessionDefaults
{
  /// <summary>Claim in the auth cookie that references the server-side token entry.</summary>
  public const string SessionIdClaimType = "token_session_id";

  /// <summary><c>HttpContext.Items</c> key used to pass the id token to the end-session request.</summary>
  public const string IdTokenHintItemKey = "oidc:id_token_hint";
}

/// <summary>
/// Authentication events that move OIDC tokens into the server-side <see cref="IUserTokenStore"/>.
/// </summary>
public static class TokenSessionEvents
{
  /// <summary>
  /// After the authorization code has been redeemed: store all tokens server-side and
  /// add only a random session id to the cookie principal.
  /// </summary>
  public static async Task OnTokenValidated(TokenValidatedContext context)
  {
    var response = context.TokenEndpointResponse
      ?? throw new InvalidOperationException("Only the authorization code flow is supported.");

    if (context.Principal?.Identity is not ClaimsIdentity identity)
    {
      throw new InvalidOperationException("The OIDC principal has no claims identity.");
    }

    var services = context.HttpContext.RequestServices;
    var store = services.GetRequiredService<IUserTokenStore>();
    var cacheOptions = services.GetRequiredService<IOptions<TokenCacheOptions>>().Value;

    var sessionId = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    await store.SetAsync(
      sessionId,
      UserTokens.FromResponse(response),
      UserTokens.GetSessionLifetime(response) ?? cacheOptions.DefaultSessionLifetime,
      context.HttpContext.RequestAborted);

    identity.AddClaim(new Claim(TokenSessionDefaults.SessionIdClaimType, sessionId));
  }

  /// <summary>Adds <c>id_token_hint</c> and <c>client_id</c> to the end-session request.</summary>
  public static Task OnRedirectToIdentityProviderForSignOut(RedirectContext context)
  {
    context.ProtocolMessage.ClientId = context.Options.ClientId;

    if (context.HttpContext.Items.TryGetValue(TokenSessionDefaults.IdTokenHintItemKey, out var value) &&
        value is string idToken)
    {
      context.ProtocolMessage.IdTokenHint = idToken;
    }

    return Task.CompletedTask;
  }

  /// <summary>
  /// Rejects the cookie when its server-side token entry no longer exists
  /// (expired refresh token, logout, cache flush).
  /// </summary>
  public static async Task OnValidatePrincipal(CookieValidatePrincipalContext context)
  {
    var sessionId = context.Principal?.FindFirstValue(TokenSessionDefaults.SessionIdClaimType);
    var store = context.HttpContext.RequestServices.GetRequiredService<IUserTokenStore>();

    if (string.IsNullOrEmpty(sessionId) ||
        await store.GetAsync(sessionId, context.HttpContext.RequestAborted) is null)
    {
      context.RejectPrincipal();
      await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
  }
}
