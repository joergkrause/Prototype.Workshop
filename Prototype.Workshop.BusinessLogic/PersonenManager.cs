using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.BusinessLogic.Exceptions;
using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;

namespace Prototype.Workshop.BusinessLogic;

public class PersonenManager(IServiceContainer services) : Manager(services)
{


  public async Task<IList<Person>> GetAllPersonen(CancellationToken token = default)
  {
    using var context = Context;

    var count = context.Personen.Count();
    if (count > 100000) throw new InvalidOperationException("Max 100000 Datensätze möglich. Paging nutzen!");

    var models = await context.Personen.ToListAsync(token);
    return models;
  }

  public async Task<bool> AddPerson(Person person, CancellationToken token = default)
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
      return result > 0; //
    }
    catch (DbUpdateException dbupdateEx)
    {
      // logging
      throw new DatabaseException();
    }
    catch (Exception)
    {
      // logging
      return false;
    }
  }

}
