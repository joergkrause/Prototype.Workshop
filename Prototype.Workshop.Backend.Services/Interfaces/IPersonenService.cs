using Prototype.Workshop.Backend.TransferModels.Person;
using Prototype.Workshop.Frontend.ViewModels.Person;

namespace Prototype.Workshop.Backend.Services.Interfaces;

public interface IPersonenService
{
  Task<IList<PersonListDto>> GetAllPersonen();
  Task<IList<PersonDataDto>> GetPersonenbyName(string name);

  Task<PersonDataDto?> GetPersonById(int id);
  Task<PersonDataDto> CreatePerson(PersonNewDto person);

  Task<PersonDataDto> UpdatePerson(PersonEditDto person);

  Task<bool> DeletePerson(int id); // PersonDeleteViewModel => id, ArztDeleteViewModel => id, PatientDeleteViewModel => id, etc.

  Task<int> CountPersonen();


}