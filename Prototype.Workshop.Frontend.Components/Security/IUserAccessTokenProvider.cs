namespace Prototype.Workshop.Frontend.Components.Security;

/// <summary>
/// Provides a valid access token for the current user, refreshing it when necessary.
/// </summary>
public interface IUserAccessTokenProvider
{
  /// <exception cref="AccessTokenUnavailableException">
  /// No valid token exists for the current user and a new login is required.
  /// </exception>
  Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}

public sealed class AccessTokenUnavailableException : Exception
{
  public AccessTokenUnavailableException(string message) : base(message)
  {
  }

  public AccessTokenUnavailableException(string message, Exception innerException) : base(message, innerException)
  {
  }
}
