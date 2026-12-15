using Microsoft.AspNetCore.Authentication;
using Prototype.Workshop.Client;
using Prototype.Workshop.Frontend.Components.Security;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.DependencyInjection;

public static class ApiServicesExtension
{

  public static IServiceCollection AddApiServices(this IServiceCollection services)
  {
    services.AddTransient<OidcAccessTokenHandler>();

    services
      .AddAuthentication(options =>
      {
        options.DefaultScheme = "Cookies";
        options.DefaultChallengeScheme = "OpenIdConnect";
      })
      .AddCookie("Cookies", options =>
      {
        options.Cookie.Name = "WorkshopFrontend";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.SlidingExpiration = true;
      })
      .AddOpenIdConnect("OpenIdConnect", options =>
      {
        options.Authority = "http://localhost:8080/realms/master";

        options.ClientId = "workshop-frontend";
        options.ClientSecret = "workshop-frontend-secret";
#if DEBUG
        options.RequireHttpsMetadata = false;
#endif
        options.ResponseType = "code";
        options.UsePkce = true;
        options.SaveTokens = true;
        options.GetClaimsFromUserInfoEndpoint = true;

        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.Scope.Add("workshop-api");

        options.ClaimActions.MapUniqueJsonKey("preferred_username", "preferred_username");
        options.ClaimActions.MapUniqueJsonKey("email", "email");
        options.ClaimActions.MapUniqueJsonKey("given_name", "given_name");
        options.ClaimActions.MapUniqueJsonKey("family_name", "family_name");

        options.TokenValidationParameters.NameClaimType = "preferred_username";
      })
      ;

    services.AddHttpClient("BackendApi").AddHttpMessageHandler<OidcAccessTokenHandler>();
    services.AddHttpClient("BackendAdminApi").AddHttpMessageHandler<OidcAccessTokenHandler>();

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
