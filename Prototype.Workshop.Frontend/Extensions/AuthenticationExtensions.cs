using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Prototype.Workshop.Frontend.Components.Security;
using Prototype.Workshop.Frontend.Security;
using StackExchange.Redis;

namespace Microsoft.Extensions.DependencyInjection;

public static class AuthenticationExtensions
{
  private static readonly string[] DefaultScopes = ["openid", "profile", "email"];

  /// <summary>
  /// Cookie + OpenID Connect (authorization code + PKCE) login with a server-side token cache.
  /// The cache backend is selected by <c>TokenCache:Provider</c> (<c>InMemory</c> or <c>Redis</c>).
  /// </summary>
  public static IServiceCollection AddFrontendAuthentication(this IServiceCollection services, IConfiguration configuration)
  {
    var oidc = configuration.GetSection(OidcSettings.SectionName).Get<OidcSettings>() ?? new OidcSettings();
    oidc.Validate();

    services.AddTokenCache(configuration);

    services.AddHttpContextAccessor();
    services.AddScoped<IUserAccessTokenProvider, UserAccessTokenProvider>();

    services
      .AddAuthentication(options =>
      {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
      })
      .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
      {
        options.Cookie.Name = "WorkshopFrontend";
        options.Cookie.HttpOnly = true;
        // Lax is required: after the cross-site OIDC callback a Strict cookie is not sent on the follow-up redirect.
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.SlidingExpiration = true;
        options.Events.OnValidatePrincipal = TokenSessionEvents.OnValidatePrincipal;
      })
      .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
      {
        options.Authority = oidc.Authority;
        options.ClientId = oidc.ClientId;
        options.ClientSecret = oidc.ClientSecret;
        options.RequireHttpsMetadata = oidc.RequireHttpsMetadata;

        options.ResponseType = OpenIdConnectResponseType.Code;
        options.UsePkce = true;
        // Tokens are kept in the server-side token cache, not in the cookie.
        options.SaveTokens = false;
        options.GetClaimsFromUserInfoEndpoint = true;

        options.SignedOutCallbackPath = "/signout-callback-oidc";
        options.SignedOutRedirectUri = "/";

        options.Scope.Clear();
        foreach (var scope in oidc.Scopes.Length > 0 ? oidc.Scopes : DefaultScopes)
        {
          options.Scope.Add(scope);
        }

        options.ClaimActions.MapUniqueJsonKey("preferred_username", "preferred_username");
        options.ClaimActions.MapUniqueJsonKey("email", "email");
        options.ClaimActions.MapUniqueJsonKey("given_name", "given_name");
        options.ClaimActions.MapUniqueJsonKey("family_name", "family_name");

        options.TokenValidationParameters.NameClaimType = "preferred_username";

        options.Events.OnTokenValidated = TokenSessionEvents.OnTokenValidated;
        options.Events.OnRedirectToIdentityProviderForSignOut = TokenSessionEvents.OnRedirectToIdentityProviderForSignOut;
      });

    services.AddAuthorization();
    services.AddCascadingAuthenticationState();

    return services;
  }

  private static void AddTokenCache(this IServiceCollection services, IConfiguration configuration)
  {
    var section = configuration.GetSection(TokenCacheOptions.SectionName);
    var cacheOptions = section.Get<TokenCacheOptions>() ?? new TokenCacheOptions();
    services.Configure<TokenCacheOptions>(section);

    var dataProtection = services
      .AddDataProtection()
      .SetApplicationName("Prototype.Workshop.Frontend");

    switch (cacheOptions.Provider)
    {
      case TokenCacheProvider.Redis:
        var connectionString = configuration.GetConnectionString("Redis")
          ?? throw new InvalidOperationException("ConnectionStrings:Redis is required for TokenCache:Provider=Redis.");

        var redisOptions = ConfigurationOptions.Parse(connectionString);
        // Keep reconnecting instead of failing permanently when Redis starts after the app.
        redisOptions.AbortOnConnectFail = false;
        var redis = new Lazy<IConnectionMultiplexer>(() => ConnectionMultiplexer.Connect(redisOptions));

        services.AddStackExchangeRedisCache(options =>
        {
          options.InstanceName = cacheOptions.InstanceName;
          options.ConnectionMultiplexerFactory = () => Task.FromResult(redis.Value);
        });

        // Shared keys: cookies and encrypted cache entries stay valid across restarts and instances.
        dataProtection.PersistKeysToStackExchangeRedis(
          () => redis.Value.GetDatabase(),
          $"{cacheOptions.InstanceName}data-protection-keys");
        break;

      default:
        services.AddDistributedMemoryCache();
        break;
    }

    services.AddSingleton<IUserTokenStore, DistributedUserTokenStore>();
  }
}
