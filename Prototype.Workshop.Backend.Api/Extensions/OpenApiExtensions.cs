using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Prototype.Workshop.Backend.Api.Security;

namespace Microsoft.Extensions.DependencyInjection;

public static class OpenApiExtensions
{
  public static IServiceCollection AddOpenApiConfiguration(this IServiceCollection services)
  {
    services.AddOpenApi(options =>
    {
      options.AddDocumentTransformer((document, context, cancellationToken) =>
      {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes[BasicSchemaDefaults.Schema] =
          new OpenApiSecurityScheme
          {
            Type = SecuritySchemeType.Http,
            Scheme = BasicSchemaDefaults.Schema.ToLowerInvariant(),
            Description = "ApiClient Name und ApiClient Geheimnis eingeben"
          };
        document.Components.SecuritySchemes[JwtBearerDefaults.AuthenticationScheme] =
          new OpenApiSecurityScheme
          {
            Type = SecuritySchemeType.OAuth2,
            Flows = new OpenApiOAuthFlows
            {
              AuthorizationCode = new OpenApiOAuthFlow
              {
                AuthorizationUrl = new Uri("http://localhost:8080/realms/master/protocol/openid-connect/auth"),
                TokenUrl = new Uri("http://localhost:8080/realms/master/protocol/openid-connect/token"),
                Scopes = new Dictionary<string, string>
                {
                  ["openid"] = "Open Id",
                  ["profile"] = "Profile",
                  ["email"] = "Email",
                  ["workshop-api"] = "Workshop API"
                }
              }
            },
          };

        return Task.CompletedTask;
      });

      options.AddOperationTransformer((operation, context, cancellationToken) =>
      {
        var metaData = context.Description.ActionDescriptor.EndpointMetadata;
        if (metaData.OfType<IAllowAnonymous>().Any())
        {
          return Task.CompletedTask;
        }
        var usesBasic = metaData.OfType<IAuthorizeData>()
            .Any(authorize => authorize.AuthenticationSchemes?
              .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
              .Contains(BasicSchemaDefaults.Schema, StringComparer.OrdinalIgnoreCase) == true);
        if (usesBasic)
        {
          operation.Security ??= [];
          operation.Security.Add(new OpenApiSecurityRequirement
          {
            [new OpenApiSecuritySchemeReference(BasicSchemaDefaults.Schema, context.Document)] = []
          });
        }

        return Task.CompletedTask;
      });

    });

    return services;
  }
}

