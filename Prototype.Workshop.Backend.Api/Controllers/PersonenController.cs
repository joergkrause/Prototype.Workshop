using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.Backend.Services.Interfaces;
using Prototype.Workshop.Backend.TransferModels.Person;
using Prototype.Workshop.Frontend.ViewModels.Person;
using System.Formats.Asn1;
using System.Net;

namespace Prototype.Workshop.Backend.Api.Controllers;

public class IPersonenServiceImpl : IPersonenService
{
  public Task<int> CountPersonen()
  {
    throw new NotImplementedException();
  }

  public Task<PersonDataDto> CreatePerson(PersonNewDto person)
  {
    throw new NotImplementedException();
  }

  public Task<bool> DeletePerson(int id)
  {
    throw new NotImplementedException();
  }

  public Task<IList<PersonListDto>> GetAllPersonen()
  {
    throw new NotImplementedException();
  }

  public Task<PersonDataDto?> GetPersonById(int id)
  {
    throw new NotImplementedException();
  }

  public Task<IList<PersonDataDto>> GetPersonenbyName(string name)
  {
    throw new NotImplementedException();
  }

  public Task<PersonDataDto> UpdatePerson(PersonEditDto person)
  {
    throw new NotImplementedException();
  }
}


[Route("api/[controller]")]
[ApiController]
public class PersonenController(IPersonenServiceImpl personenService) : ControllerBase
{

  [HttpGet("count", Name = "Count")]
  [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(int))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  public async Task<IActionResult> CountPersonen()
  {
    try
    {
      var result = await personenService.CountPersonen();
      return Ok(result);
    }
    catch(Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }

  [HttpGet(Name = "All")]
  [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IList<PersonListDto>))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  public async Task<IActionResult> GetAll()
  {
    try
    {
      var result = await personenService.GetAllPersonen();
      return Ok(result);
    }
    catch (Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }

  [HttpGet("{id}", Name = "ById")]
  [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PersonEditDto))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(void))]
  public async Task<IActionResult> GetById(int id)
  {
    try
    {
      var person = await personenService.GetPersonById(id);
      if (person is null)
      {
        return NotFound();
      }
      return Ok(person);
    }
    catch (Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }


  [HttpPost(Name = "Create")]
  [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PersonDataDto))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  public async Task<IActionResult> Create(PersonNewDto person)
  {
    try
    {
      // base.TryValidateModel(person);
      var newPerson = await personenService.CreatePerson(person);
      return Created($"/{newPerson.Id}", newPerson);
    }
    catch(Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }

}
