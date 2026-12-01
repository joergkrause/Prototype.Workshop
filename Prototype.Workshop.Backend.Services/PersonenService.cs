using Prototype.Workshop.Backend.Services.Interfaces;
using Prototype.Workshop.Frontend.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype.Workshop.Backend.Services;

public class PersonenService : IPersonenService
{
  public async Task<int> CountPersonen()
  {
    throw new NotImplementedException();
  }

  public async Task<IList<PersonViewModel>> GetAllPersonen()
  {
    throw new NotImplementedException();
  }

  public async Task<IList<PersonViewModel>> GetPersonenbyName(string name)
  {
    throw new NotImplementedException();
  }
}
