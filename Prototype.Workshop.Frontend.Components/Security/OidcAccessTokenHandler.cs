using System.Net.Http.Headers;

namespace Prototype.Workshop.Frontend.Components.Security;

/// <summary>
/// Attaches the current user's access token to outgoing backend requests.
/// Token storage and refresh are delegated to <see cref="IUserAccessTokenProvider"/>,
/// so this handler works both during prerendering and inside interactive Blazor circuits.
/// </summary>
public sealed class OidcAccessTokenHandler(IUserAccessTokenProvider tokenProvider) : DelegatingHandler
{
  protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
  {
    var accessToken = await tokenProvider.GetAccessTokenAsync(cancellationToken);
    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

    return await base.SendAsync(request, cancellationToken);
  }
}