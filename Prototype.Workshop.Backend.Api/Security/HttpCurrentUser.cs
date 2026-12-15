using Prototype.Workshop.Persistence.Security;
using System.Security.Claims;

namespace Prototype.Workshop.Backend.Api.Security;

public class HttpCurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{

  private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

  public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

  public string? Subject => Principal?.FindFirst("sub")?.Value;

  public string? UserName => Principal?.FindFirst("preferred_username")?.Value;

  public string? Email => Principal?.FindFirst(ClaimTypes.Email)?.Value;

  public IReadOnlyCollection<string> Roles => Principal?
    .FindAll(ClaimTypes.Role)
    .Select(c => c.Value)
    .Distinct(StringComparer.Ordinal)
    .ToArray() ?? [];
}
