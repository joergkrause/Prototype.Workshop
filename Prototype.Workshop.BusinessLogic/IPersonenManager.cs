using Prototype.Workshop.Backend.DomainModels;

namespace Prototype.Workshop.BusinessLogic;

public interface IPersonenManager
{
  Task<(bool, int)> AddPerson(Person person, CancellationToken token = default);
  Task<int> Count();
  Task<IList<Person>> GetAllPersonen(CancellationToken token = default);
  Task<Person?> GetById(int id);
  Task<IList<Person>> GetPersonenByName(string name);
}