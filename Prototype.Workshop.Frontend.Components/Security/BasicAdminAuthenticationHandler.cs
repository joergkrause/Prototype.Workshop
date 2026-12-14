using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens.Experimental;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace Prototype.Workshop.Frontend.Components.Security;

public class BasicAdminAuthenticationHandler : DelegatingHandler
{

  private readonly string _credentials;

  public BasicAdminAuthenticationHandler(IConfiguration configuration)
  {
    var username = configuration["Authentication:AdminService:Username"];
    var password = configuration["Authentication:AdminService:Password"];

    if (string.IsNullOrEmpty(username) ||
        string.IsNullOrEmpty(password) ||
        username.Contains(':'))
    {
      throw new InvalidOperationException("Backend API Key missing");
    }

    _credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));

  }

  protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
  {
#if !DEBUG
    if (request.RequestUri?.Scheme != Uri.UriSchemeHttps)
    {
      throw new InvalidOperationException("BASIC requires https");
    }
#endif
    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _credentials);

    return base.SendAsync(request, cancellationToken);
  }

}
