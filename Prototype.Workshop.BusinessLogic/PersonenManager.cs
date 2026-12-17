using Microsoft.EntityFrameworkCore;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.BusinessLogic.Exceptions;

namespace Prototype.Workshop.BusinessLogic;

public class PersonenManager(IServiceProvider services) : Manager(services), IPersonenManager
{

  public async Task<int> Count()
  {
    var context = Context;

    return await context.Personen.CountAsync();
  }

  public async Task<IList<Person>> GetAllPersonen(CancellationToken token = default)
  {
    var context = Context;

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
    var context = Context;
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
    ArgumentOutOfRangeException.ThrowIfNegative(id, nameof(id));
    ArgumentOutOfRangeException.ThrowIfZero(id, nameof(id));

    var context = Context;
    var result = await context.Personen.FindAsync(id);
    return result;
  }

  public async Task<IList<Person>> GetPersonenByName(string name)
  {
    ArgumentNullException.ThrowIfNull(name, nameof(name));

    var context = Context;  // '%' + name + '%'
    var result = await context.Personen
      .Where(p => EF.Functions.Collate(p.Nachname, "SQL_Latin1_General_CP1_CI_AS")
      .Contains(name))
      .ToListAsync();
    return result;
  }
}
