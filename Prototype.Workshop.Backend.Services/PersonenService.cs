using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.Backend.Services.Interfaces;
using Prototype.Workshop.Backend.TransferModels.Person;
using Prototype.Workshop.BusinessLogic;
using Prototype.Workshop.BusinessLogic.Exceptions;
using Prototype.Workshop.Frontend.ViewModels.Person;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Text;

namespace Prototype.Workshop.Backend.Services;

public abstract class ServicesBase(IServiceProvider services)
{
  protected IMapper Mapper => services.GetRequiredService<IMapper>();

}

public class PersonenService(IServiceProvider services) : ServicesBase(services), IPersonenService
{

  private IPersonenManager PersonenManager => services.GetRequiredService<IPersonenManager>();

  public async Task<int> CountPersonen()
  {
    return await PersonenManager.Count();
  }

  public async Task<PersonDataDto> CreatePerson(PersonNewDto personDto)
  {
    ArgumentNullException.ThrowIfNull(personDto, nameof(personDto));

    Validator.ValidateObject(personDto, new ValidationContext(personDto), validateAllProperties: true);

    var personModel = Mapper.Map<Person>(personDto);
    var (success, id) = await PersonenManager.AddPerson(personModel); // Mock
    if (success)
    {
      var newPerson = await PersonenManager.GetById(id); // Mock + Spy
      if (newPerson != null)
      {
        var resultModel = Mapper.Map<PersonDataDto>(newPerson);
        return resultModel; // Assert
      }
    }
    throw new InvalidOperationException("Failed to create person.");
  }

  public Task<bool> DeletePerson(int id)
  {
    throw new NotImplementedException();
  }

  public async Task<IList<PersonListDto>> GetAllPersonen()
  {
    var result = await PersonenManager.GetAllPersonen();
    var personen = Mapper.Map<IList<PersonListDto>>(result);

    return personen;
  }

  public async Task<PersonDataDto?> GetPersonById(int id)
  {
    var result = await PersonenManager.GetById(id);
    if (result == null)
    {
      return null;
    }
    var personDto = Mapper.Map<PersonDataDto>(result);
    return personDto;
  }

  public async Task<IList<PersonDataDto>> GetPersonenbyName(string name)
  {
    var result = await PersonenManager.GetPersonenByName(name);
    var personenDtos = Mapper.Map<IList<PersonDataDto>>(result);
    return personenDtos;
  }

  public Task<PersonDataDto> UpdatePerson(PersonEditDto personDto)
  {
    // guard
    ArgumentNullException.ThrowIfNull(personDto, nameof(personDto));
    // validation
    Validator.ValidateObject(personDto, new ValidationContext(personDto), validateAllProperties: true);

    throw new NotImplementedException();
  }

}
