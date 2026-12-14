using Prototype.Workshop.Frontend.ViewModels.Person;

namespace Prototype.Workshop.Frontend.Components.Services;

public interface IPersonenService
{
  Task<IList<PersonListViewModel>> GetAllPersonen();
  Task<IList<PersonViewModel>> GetPersonenbyName(string name);

  Task<PersonEditViewModel?> GetPersonById(int id);
  Task<PersonViewModel> CreatePerson(PersonNewViewModel person);

  Task<PersonViewModel> UpdatePerson(PersonEditViewModel person);

  Task<bool> DeletePerson(int id); // PersonDeleteViewModel => id, ArztDeleteViewModel => id, PatientDeleteViewModel => id, etc.

  Task<int> CountPersonen();

}
