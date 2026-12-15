using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.DependencyInjection;
using Prototype.Workshop.Persistence;
using Prototype.Workshop.Persistence.Security;
using System.ComponentModel.Design;

namespace Prototype.Workshop.BusinessLogic;

//Blazor only
//public class PersonenDbContextFactory(IDbContextFactory<PersonenDbContext> factory)
//{
//  public PersonenDbContext GetContext()
//  {
//    return factory.CreateDbContext();
//  }
//}


public abstract class Manager(IServiceProvider serviceContainer)
{
  protected PersonenDbContext Context => serviceContainer.GetRequiredService<PersonenDbContext>();
  protected ICurrentUser CurrentUser => serviceContainer.GetRequiredService<ICurrentUser>();
}