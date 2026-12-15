using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Prototype.Workshop.Client;
using Prototype.Workshop.Frontend.Components.Security;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.DependencyInjection;

public static class ApiServicesExtension
{

  private const string BackendTransportClient = "BackendTransport";

  /// <summary>
  /// Backend API clients that forward the logged-in user's access token.
  /// Clients are scoped (one per Blazor circuit / request) so the token handler
  /// resolves the current user from the circuit's <c>AuthenticationStateProvider</c>.
  /// Requires <c>AddFrontendAuthentication</c>.
  /// </summary>
  public static IServiceCollection AddApiServices(this IServiceCollection services)
  {
    // Pooled primary handler only; the token handler is added per scope in CreateUserApiClient.
    services.AddHttpClient(BackendTransportClient);

    services.AddKeyedScoped<IApiClient>("BackendApi", (services, key) => CreateUserApiClient(services));
    services.AddKeyedScoped<IApiClient>("BackendAdminApi", (services, key) => CreateUserApiClient(services));

    return services;
  }

  private static ApiClient CreateUserApiClient(IServiceProvider services)
  {
    var configuration = services.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["BackendApi:BaseUrl"] ?? throw new InvalidOperationException("BACKEND API must be configured");

#if !DEBUG
    if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
        uri.Scheme != Uri.UriSchemeHttps)
    {
      throw new InvalidOperationException("BACKEND API must use https");
    }
#endif

    // Handlers registered via AddHttpMessageHandler run in their own DI scope and cannot see the
    // circuit's user, so the token handler is created from the current scope instead.
    var tokenHandler = ActivatorUtilities.CreateInstance<OidcAccessTokenHandler>(services);
    tokenHandler.InnerHandler = services
      .GetRequiredService<IHttpMessageHandlerFactory>()
      .CreateHandler(BackendTransportClient);

    // The inner handler is owned by the factory and must not be disposed with the client.
    var httpClient = new HttpClient(tokenHandler, disposeHandler: false);

    return new ApiClient(httpClient) { BaseUrl = baseUrl };
  }

  public static IServiceCollection AddBasicApiServices(this IServiceCollection services)
  {
    services.AddTransient<BasicAuthenticationHandler>();
    services.AddTransient<BasicAdminAuthenticationHandler>();

    services.AddHttpClient("BackendApi").AddHttpMessageHandler<BasicAuthenticationHandler>();
    services.AddHttpClient("BackendAdminApi").AddHttpMessageHandler<BasicAdminAuthenticationHandler>();

    services.AddKeyedSingleton<IApiClient>("BackendApi", (services, key) =>
    {
      var configuration = services.GetRequiredService<IConfiguration>();
      var baseUrl = configuration["BackendApi:BaseUrl"] ?? throw new InvalidOperationException("BACKEND API must be configured");

#if !DEBUG
  if(!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
      uri.Scheme != Uri.UriSchemeHttps) 
  {
    throw new InvalidOperationException("BACKEND API must use https");
  }
#endif

      var httpClient = services.GetRequiredService<IHttpClientFactory>().CreateClient("BackendApi");

      return new ApiClient(httpClient) { BaseUrl = baseUrl };
    });

    services.AddKeyedSingleton<IApiClient>("BackendAdminApi", (services, key) =>
    {
      var configuration = services.GetRequiredService<IConfiguration>();
      var baseUrl = configuration["BackendApi:BaseUrl"] ?? throw new InvalidOperationException("BACKEND API must be configured");

#if !DEBUG
  if(!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
      uri.Scheme != Uri.UriSchemeHttps) 
  {
    throw new InvalidOperationException("BACKEND API must use https");
  }
#endif

      var httpClient = services.GetRequiredService<IHttpClientFactory>().CreateClient("BackendAdminApi");

      return new ApiClient(httpClient) { BaseUrl = baseUrl };
    });



    return services;
  }

}
