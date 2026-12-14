using AutoMapper;
using Prototype.Workshop.Client;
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

public class PersonenService(IApiClient api, IMapper mapper) : IPersonenService
{
  public async Task<int> CountPersonen()
  {
    var dto = await api.CountAsync();
    return dto;
  }

  public async Task<PersonViewModel> CreatePerson(PersonNewViewModel person)
  {
    var personDto = mapper.Map<PersonNewDto>(person);
    var result = await api.CreateAsync(personDto);
    var viewModel = mapper.Map<PersonViewModel>(result);

    return viewModel;
  }

  public async Task<bool> DeletePerson(int id)
  {
    var result = await api.PersonenDELETEAsync(id);
    return result != null;
  }

  public async Task<IList<PersonListViewModel>> GetAllPersonen()
  {
    var dtos = await api.AllAsync();
    var result = mapper.Map<IList<PersonListViewModel>>(dtos);

    return result;
  }

  public async Task<PersonEditViewModel?> GetPersonById(int id)
  {
    var dto = await api.ByIdAsync(id);
    if (dto == null) return null;

    var result = mapper.Map<PersonEditViewModel>(dto);
    return result;
  }

  public async Task<IList<PersonViewModel>> GetPersonenbyName(string name)
  {
    var dtos = await api.ByNameAsync(name);
    var result = mapper.Map<IList<PersonViewModel>>(dtos);

    return result;
  }

  public async Task<PersonViewModel> UpdatePerson(PersonEditViewModel person)
  {
    var dto = mapper.Map<PersonEditDto>(person);
    var result = await api.PersonenPUTAsync(person.Id, dto);

    var viewmodel = mapper.Map<PersonViewModel>(result);

    return viewmodel;
  }
}
