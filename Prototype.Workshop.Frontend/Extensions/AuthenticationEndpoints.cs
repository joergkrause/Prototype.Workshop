using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Prototype.Workshop.Frontend.Security;
using System.Security.Claims;

namespace Microsoft.AspNetCore.Builder;

public static class AuthenticationEndpoints
{
  public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder endpoints)
  {
    endpoints.MapGet("/login", (string? returnUrl) =>
      Results.Challenge(
        new AuthenticationProperties { RedirectUri = IsLocalUrl(returnUrl) ? returnUrl : "/" },
        [OpenIdConnectDefaults.AuthenticationScheme]))
      .AllowAnonymous();

    endpoints.MapPost("/logout", async (HttpContext context, IAntiforgery antiforgery, IUserTokenStore tokenStore) =>
    {
      if (!await antiforgery.IsRequestValidAsync(context))
      {
        return Results.BadRequest();
      }

      if (context.User.Identity?.IsAuthenticated != true)
      {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Results.LocalRedirect("/");
      }

      var sessionId = context.User.FindFirstValue(TokenSessionDefaults.SessionIdClaimType);
      if (!string.IsNullOrEmpty(sessionId))
      {
        var tokens = await tokenStore.GetAsync(sessionId, context.RequestAborted);
        if (tokens?.IdToken is not null)
        {
          context.Items[TokenSessionDefaults.IdTokenHintItemKey] = tokens.IdToken;
        }

        await tokenStore.RemoveAsync(sessionId, context.RequestAborted);
      }

      // Deletes the local cookie and redirects to the provider's end_session_endpoint (from discovery).
      return Results.SignOut(
        new AuthenticationProperties { RedirectUri = "/" },
        [CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme]);
    })
    .AllowAnonymous();

    return endpoints;
  }

  // Prevents open redirects such as "//evil.example" or "/\evil.example".
  private static bool IsLocalUrl(string? url) =>
    !string.IsNullOrEmpty(url) &&
    url[0] == '/' &&
    (url.Length == 1 || (url[1] != '/' && url[1] != '\\'));
}
