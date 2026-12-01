using Prototype.Workshop.Backend.Services.Interfaces;
using Prototype.Workshop.Frontend.ViewModels.Person;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype.Workshop.Backend.Services;

public class PersonenService : IPersonenService
{
  // Testdaten : später in eine Datenbank auslagern
  private readonly List<PersonListViewModel> _personen = new List<PersonListViewModel>
  {
    new PersonListViewModel { Id = 1, PersonalNummer = "123", Vorname = "Max", Nachname = "Mustermann", Abteilung = "IT" },
    new PersonListViewModel { Id = 2, PersonalNummer = "456", Vorname = "Erika", Nachname = "Musterfrau", Abteilung = "HR" },
    new PersonListViewModel { Id = 3, PersonalNummer = "789", Vorname = "John", Nachname = "Doe", Abteilung = "Finance" }
  };

  public PersonenService()
  {
    
  }

  public async Task<int> CountPersonen()
  {
    return await Task.FromResult(_personen.Count);
  }

  public Task<PersonEditViewModel> CreatePerson(PersonNewViewModel person)
  {
    throw new NotImplementedException();
  }

  public Task<bool> DeletePerson(int id)
  {
    throw new NotImplementedException();
  }

  public async Task<IList<PersonListViewModel>> GetAllPersonen()
  {
    return await Task.FromResult(_personen);
  }

  public async Task<PersonEditViewModel?> GetPersonById(int id)
  {
    var result = _personen.SingleOrDefault(p => p.Id == id);
    if (result == null)
    {
      return null;
    }
    return await Task.FromResult(new PersonEditViewModel
    {
      Id = result.Id,
      Vorname = result.Vorname,
      Nachname = result.Nachname,
      PersonalNummer = result.PersonalNummer,
      Abteilung = result.Abteilung      
    });
  }

  public async Task<IList<PersonListViewModel>> GetPersonenbyName(string name)
  {
    var result = _personen.Where(p => p.Nachname.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
    return await Task.FromResult(result);
  }

  public Task<PersonEditViewModel> UpdatePerson(PersonEditViewModel person)
  {
    throw new NotImplementedException();
  }

}
