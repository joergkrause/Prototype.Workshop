using Prototype.Workshop.Client;
using Prototype.Workshop.Frontend.Components.Security;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.DependencyInjection;

public static class ApiServicesExtension
{

  public static IServiceCollection AddApiServices(this IServiceCollection services)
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
