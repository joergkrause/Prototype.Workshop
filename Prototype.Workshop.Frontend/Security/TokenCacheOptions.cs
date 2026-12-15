namespace Prototype.Workshop.Frontend.Security;

public enum TokenCacheProvider
{
  InMemory,
  Redis
}

/// <summary>
/// Server-side token cache settings, bound from <c>TokenCache</c>.
/// </summary>
public sealed class TokenCacheOptions
{
  public const string SectionName = "TokenCache";

  /// <summary><c>InMemory</c> (single instance) or <c>Redis</c> (uses <c>ConnectionStrings:Redis</c>).</summary>
  public TokenCacheProvider Provider { get; set; } = TokenCacheProvider.InMemory;

  /// <summary>Key prefix for Redis entries.</summary>
  public string InstanceName { get; set; } = "workshop-frontend:";

  /// <summary>Access tokens are refreshed when they expire within this window.</summary>
  public TimeSpan RefreshBeforeExpiry { get; set; } = TimeSpan.FromMinutes(1);

  /// <summary>Cache lifetime when the identity provider does not return <c>refresh_expires_in</c>.</summary>
  public TimeSpan DefaultSessionLifetime { get; set; } = TimeSpan.FromHours(8);
}
