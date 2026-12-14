using Prototype.Workshop.Backend.Api.Security;
using System.Security.Claims;

namespace Microsoft.Extensions.DependencyInjection;

public static class AuthenticationExtentions
{
  public static IServiceCollection AddServiceAuthentication(this IServiceCollection services)
  {
    services.AddAuthentication(BasicSchemaDefaults.Schema)
      .AddScheme<BasicAuthenticationSchemeOptions, ServiceBasicAuthenticationHandler>(
        BasicSchemaDefaults.Schema,
        options => options.Realm = "service"
      );

    services.AddAuthorization(options =>
    {
      options.AddPolicy(BasicSchemaDefaults.PersonenAccess, policy =>
      {
        policy.AddAuthenticationSchemes(BasicSchemaDefaults.Schema);
        policy.RequireAuthenticatedUser();
        policy.RequireClaim(ClaimTypes.NameIdentifier, "allowed-service");
      });
      options.AddPolicy(BasicSchemaDefaults.PersonenAdminAccess, policy =>
      {
        policy.AddAuthenticationSchemes(BasicSchemaDefaults.Schema);
        policy.RequireUserName("apiAdminClient");
        policy.RequireClaim(ClaimTypes.NameIdentifier, "allowed-admin");
      });
    });

    return services;
  }
}
