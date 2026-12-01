using System.Reflection;

namespace Prototype.Workshop.Frontend.Composition;
public static class RegistrationExtensions
{
  internal static Assembly[] GetAdditionalRazorAssemblies()
  {
    var hostAssemblies = new[]
    {
      typeof(Prototype.Workshop.Frontend.Components.Components.Personen.PersonenList).Assembly
    };
    return hostAssemblies;
  }
}
