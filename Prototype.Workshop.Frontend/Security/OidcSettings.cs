namespace Prototype.Workshop.Frontend.Security;

/// <summary>
/// OpenID Connect client settings, bound from <c>Authentication:OAuth</c>.
/// Endpoints (authorize, token, end-session, userinfo) are discovered from the
/// authority's <c>.well-known/openid-configuration</c> document.
/// </summary>
public sealed class OidcSettings
{
  public const string SectionName = "Authentication:OAuth";

  public string Authority { get; set; } = string.Empty;

  public string ClientId { get; set; } = string.Empty;

  public string ClientSecret { get; set; } = string.Empty;

  public bool RequireHttpsMetadata { get; set; } = true;

  public string[] Scopes { get; set; } = [];

  public void Validate()
  {
    if (string.IsNullOrWhiteSpace(Authority) || !Uri.TryCreate(Authority, UriKind.Absolute, out _))
    {
      throw new InvalidOperationException($"{SectionName}:Authority must be an absolute URL.");
    }

    if (string.IsNullOrWhiteSpace(ClientId))
    {
      throw new InvalidOperationException($"{SectionName}:ClientId is missing.");
    }

    if (string.IsNullOrWhiteSpace(ClientSecret))
    {
      throw new InvalidOperationException(
        $"{SectionName}:ClientSecret is missing. Use 'dotnet user-secrets set \"{SectionName}:ClientSecret\" <secret>'.");
    }
  }
}
