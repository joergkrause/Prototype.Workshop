using Microsoft.AspNetCore.Authentication;

namespace Prototype.Workshop.Backend.Api.Security;

public class BasicAuthenticationSchemeOptions : AuthenticationSchemeOptions
{
  public string Realm { get; set; }
}
