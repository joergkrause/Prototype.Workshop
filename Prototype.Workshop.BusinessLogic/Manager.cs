using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.DependencyInjection;
using Prototype.Workshop.Persistence;
using System.ComponentModel.Design;

namespace Prototype.Workshop.BusinessLogic;

public class PersonenDbContextFactory(IDbContextFactory<PersonenDbContext> factory)
{
  public PersonenDbContext GetContext()
  {
    return factory.CreateDbContext();
  }
}


public abstract class Manager(IServiceContainer serviceContainer)
{
  protected PersonenDbContext Context => serviceContainer.GetRequiredService<PersonenDbContextFactory>().GetContext();
}