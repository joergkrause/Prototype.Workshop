using Prototype.Workshop.Frontend.ViewModels.Person;

namespace Prototype.Workshop.Backend.Services.Interfaces;

public interface IPersonenService
{
  Task<IList<PersonListViewModel>> GetAllPersonen();
  Task<IList<PersonListViewModel>> GetPersonenbyName(string name);

  Task<PersonEditViewModel?> GetPersonById(int id);
  Task<PersonEditViewModel> CreatePerson(PersonNewViewModel person);

  Task<PersonEditViewModel> UpdatePerson(PersonEditViewModel person);

  Task<bool> DeletePerson(int id); // PersonDeleteViewModel => id, ArztDeleteViewModel => id, PatientDeleteViewModel => id, etc.

  Task<int> CountPersonen();


}