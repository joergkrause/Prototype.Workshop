using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.BusinessLogic.Exceptions;
using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;

namespace Prototype.Workshop.BusinessLogic;

public class PersonenManager(IServiceProvider services) : Manager(services), IPersonenManager
{

  public async Task<int> Count()
  {
    using var context = Context;

    return await context.Personen.CountAsync();
  }

  public async Task<IList<Person>> GetAllPersonen(CancellationToken token = default)
  {
    using var context = Context;

    var count = context.Personen.Count();

    if (!CurrentUser.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase) == false)
    {
      if (count > 100000) throw new InvalidOperationException("Max 100000 Datensätze möglich. Paging nutzen!");
    }

    var models = await context.Personen.ToListAsync(token);
    return models;
  }

  public async Task<(bool, int)> AddPerson(Person person, CancellationToken token = default)
  {
    // Gate
    ArgumentNullException.ThrowIfNull(person, nameof(person));

    // disposable,scoped context
    using var context = Context;
    context.Personen.Add(person);

    // logic, async, error handling
    try
    {
      var result = await context.SaveChangesAsync(token);
      return (result > 0, person.Id); //
    }
    catch (DbUpdateException dbupdateEx)
    {
      // logging
      throw new DatabaseException();
    }
    catch (Exception)
    {
      // logging
      return (false, 0);
    }
  }

  public async Task<Person?> GetById(int id)
  {
    using var context = Context;
    var result = await context.Personen.FindAsync(id);
    return result;
  }

  public async Task<IList<Person>> GetPersonenByName(string name)
  {
    ArgumentNullException.ThrowIfNull(name, nameof(name));

    using var context = Context;
    var result = await context.Personen.Where(p => p.Nachname.Contains(name, StringComparison.OrdinalIgnoreCase)).ToListAsync();
    return result;
  }
}
