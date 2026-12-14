using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Prototype.Workshop.Client;
using Prototype.Workshop.Frontend.ViewModels.Person;

namespace Prototype.Workshop.Frontend.Components.Services;

public class PersonenService(IServiceProvider provider) : IPersonenService
{

  private readonly IApiClient apiClient = provider.GetRequiredKeyedService<IApiClient>("BackendApi");
  private readonly IApiClient apiAdminClient = provider.GetRequiredKeyedService<IApiClient>("BackendAdminApi");
  private readonly IMapper mapper = provider.GetRequiredService<IMapper>();

  public async Task<int> CountPersonen()
  {
    var dto = await apiClient.CountAsync();
    return dto;
  }

  public async Task<PersonViewModel> CreatePerson(PersonNewViewModel person)
  {
    var personDto = mapper.Map<PersonNewDto>(person);
    var result = await apiAdminClient.CreateAsync(personDto);
    var viewModel = mapper.Map<PersonViewModel>(result);

    return viewModel;
  }

  public async Task<bool> DeletePerson(int id)
  {
    var result = await apiAdminClient.DeleteAsync(id);
    return result != null;
  }

  public async Task<IList<PersonListViewModel>> GetAllPersonen()
  {
    var dtos = await apiClient.AllAsync();
    var result = mapper.Map<IList<PersonListViewModel>>(dtos);

    return result;
  }

  public async Task<PersonEditViewModel?> GetPersonById(int id)
  {
    var dto = await apiClient.ByIdAsync(id);
    if (dto == null) return null;

    var result = mapper.Map<PersonEditViewModel>(dto);
    return result;
  }

  public async Task<IList<PersonViewModel>> GetPersonenbyName(string name)
  {
    var dtos = await apiClient.ByNameAsync(name);
    var result = mapper.Map<IList<PersonViewModel>>(dtos);

    return result;
  }

  public async Task<PersonViewModel> UpdatePerson(PersonEditViewModel person)
  {
    var dto = mapper.Map<PersonEditDto>(person);
    var result = await apiAdminClient.UpdateAsync(person.Id, dto);

    var viewmodel = mapper.Map<PersonViewModel>(result);

    return viewmodel;
  }
}
