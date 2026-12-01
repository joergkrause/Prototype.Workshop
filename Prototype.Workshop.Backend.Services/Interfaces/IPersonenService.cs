using Prototype.Workshop.Frontend.ViewModels;

namespace Prototype.Workshop.Backend.Services.Interfaces;

public interface IPersonenService
{
  Task<IList<PersonViewModel>> GetAllPersonen();
  Task<IList<PersonViewModel>> GetPersonenbyName(string name);

  Task<int> CountPersonen();


}