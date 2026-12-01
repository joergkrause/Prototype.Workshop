using System.Reflection;

namespace Prototype.Workshop.Frontend.Composition;
public static class RegistrationExtensions
{
  internal static Assembly[] GetAdditionalRazorAssemblies()
  {
    var hostAssemblies = new[]
    {
      typeof(Prototype.Workshop.Frontend.Components.Features.Personen.Components.PersonenList).Assembly
    };
    return hostAssemblies;
  }
}
