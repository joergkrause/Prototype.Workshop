using Prototype.Workshop.Persistence.Security;

namespace Prototype.Workshop.Tests.IntegrationTests
{
  internal class TestCurrentUser(string userName, string role) : ICurrentUser
  {
    public bool IsAuthenticated => true;

    public string? Subject => "sub-1234";

    public string? UserName => userName;

    public string? Email => "test@test.local";

    public IReadOnlyCollection<string> Roles => new[] { role };
  }
}