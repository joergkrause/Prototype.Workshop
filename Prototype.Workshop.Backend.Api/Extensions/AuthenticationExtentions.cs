using Microsoft.AspNetCore.Authentication.JwtBearer;
using Prototype.Workshop.Backend.Api.Security;
using System.Security.Claims;

namespace Microsoft.Extensions.DependencyInjection;

public static class AuthenticationExtentions
{
  public static IServiceCollection AddServiceAuthentication(this IServiceCollection services)
  {
    services.AddAuthentication()
      .AddScheme<BasicAuthenticationSchemeOptions, ServiceBasicAuthenticationHandler>(
        BasicSchemaDefaults.Schema,
        options => options.Realm = "service"
      )
      .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
      {
        options.Authority = "http://localhost:8080/realms/master"; // keycloak

        options.Audience = "workshop-api";
        options.RequireHttpsMetadata = false;
        options.MapInboundClaims = false;
        options.SaveToken = true;

        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
          ValidateAudience = true,
          ValidAudiences = new[] { "workshop-api" },
          ValidateIssuer = true,
          ValidIssuers = new[] { "http://localhost:8080/realms/master" },
          ValidateLifetime = true,
          ValidateIssuerSigningKey = true,
          ClockSkew = TimeSpan.FromMinutes(1),
          NameClaimType = "preferred_username",
          RoleClaimType = "role" // ASP.NET "roles"
        };

        options.Events = new JwtBearerEvents
        {
          OnTokenValidated = context =>
          {
            // Custom logic after token validation, if needed
            Console.WriteLine("Token validated successfully.");
            return Task.CompletedTask;
          },
          OnAuthenticationFailed = context =>
          {
            // Handle authentication failures, if needed
            Console.WriteLine($"Authentication failed: {context.Exception.Message}");
            return Task.CompletedTask;
         }          
        };

      })
      ;

    services.AddAuthorization(options =>
    {
      options.AddPolicy(BasicSchemaDefaults.PersonenAccess, policy =>
      {
#if DEBUG
        policy.AddAuthenticationSchemes(BasicSchemaDefaults.Schema, JwtBearerDefaults.AuthenticationScheme);
#else
        policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme);
#endif
        policy.RequireAuthenticatedUser();
        // policy.RequireClaim(ClaimTypes.NameIdentifier, "allowed-service");
      });
      options.AddPolicy(BasicSchemaDefaults.PersonenAdminAccess, policy =>
      {
#if DEBUG
        policy.AddAuthenticationSchemes(BasicSchemaDefaults.Schema, JwtBearerDefaults.AuthenticationScheme);
#else
        policy.AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme);
#endif
        policy.RequireAuthenticatedUser();
        policy.RequireAssertion(context =>
        {
          var isInRole = context.User.IsInRole("admin");
          var hasAdminClaim = context.User.HasClaim(c => c.Type == ClaimTypes.NameIdentifier && c.Value == "allowed-admin");
          return isInRole || hasAdminClaim;
        });
      });
    });

    return services;
  }
}
