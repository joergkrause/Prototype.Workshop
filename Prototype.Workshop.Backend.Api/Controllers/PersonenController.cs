using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Prototype.Workshop.Backend.Api.Security;
using Prototype.Workshop.Backend.Services.Interfaces;
using Prototype.Workshop.Backend.TransferModels.Person;

namespace Prototype.Workshop.Backend.Api.Controllers;

//public partial class PersonenServiceImpl(IPersonenService personenService) : IPersonenService
//{
//  public async Task<int> CountPersonen()
//  {
//    return await personenService.CountPersonen();
//  }

//  public async Task<PersonDataDto> CreatePerson(PersonNewDto person)
//  {
//    return await personenService.CreatePerson();
//  }

//  public async Task<bool> DeletePerson(int id)
//  {
//    return await personenService.DeletePerson(id);
//  }

//  public async Task<IList<PersonListDto>> GetAllPersonen()
//  {
//    return await personenService.GetAllPersonen();
//  }

//  public async Task<PersonDataDto?> GetPersonById(int id)
//  {
//    return await personenService.GetPersonById(id);
//  }

//  public async Task<IList<PersonDataDto>> GetPersonenbyName(string name)
//  {
//    return await personenService.GetPersonenbyName(name);
//  }

//  public Task<PersonDataDto> UpdatePerson(PersonEditDto person)
//  {
//    return await personenService.UpdatePerson(person);
//  }
//}

[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = BasicSchemaDefaults.PersonenAccess)]
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
[Consumes("application/json")]
[ProducesErrorResponseType(typeof(void))]
[ProducesResponseType(StatusCodes.Status501NotImplemented)]
[ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(string))]
[ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(string))]
public class PersonenController(IPersonenService personenService, IPersonenReadOnlyService personenReadOnlyService) : ControllerBase
{

  [HttpGet("count", Name = "Count")]
  [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(int))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  public async Task<IActionResult> CountPersonen()
  {
    try
    {
      var result = await personenReadOnlyService.CountPersonen();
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
      var result = await personenReadOnlyService.GetAllPersonen();
      return Ok(result);
    }
    catch (Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }

  [HttpGet("{id:int}", Name = "ById")]
  [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PersonEditDto))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(void))]
  public async Task<IActionResult> GetById(int id)
  {
    try
    {
      var person = await personenReadOnlyService.GetPersonById(id);
      if (person is null)
      {
        return NotFound();
      }
      return Ok(person);
    }
    catch (NotImplementedException)
    {
      // Logging...
      throw;
    }
    catch (Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }

  [HttpPost("querybuilder", Name = "ByQuery")]
  public async Task<IActionResult> GetByQuery([FromBody()] QueryCommand query)
  {
    throw new NotImplementedException();
  }

  // api/Personen/search?query=abc
  [HttpGet("search", Name = "ByName")]
  [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IList<PersonDataDto>))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(void))]
  public async Task<IActionResult> GetByName([FromQuery(Name = "query")] string query)
  {
    try
    {
      var personen = await personenReadOnlyService.GetPersonenbyName(query);
      if (personen is null || personen is IList<PersonDataDto> list && list.Count == 0)
      {
        return NotFound();
      }
      return Ok(personen);
    }
    catch (NotImplementedException)
    {
      // Logging...
      throw;
    }
    catch (Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }


  [Authorize(Policy = BasicSchemaDefaults.PersonenAdminAccess)]
  [HttpPost(Name = "Create")]
  [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PersonDataDto))]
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

  [Authorize(Policy = BasicSchemaDefaults.PersonenAdminAccess)]
  [HttpPut("{personId:int}", Name = "Update")]
  [ProducesResponseType(StatusCodes.Status202Accepted, Type = typeof(PersonDataDto))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  public async Task<IActionResult> Update([FromRoute] int personId, [FromBody] PersonEditDto person)
  {
    try
    {
      // base.TryValidateModel(person);
      var updatedPerson = await personenService.UpdatePerson(person);
      return Accepted(updatedPerson);
    }
    catch (Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }

  [Authorize(Policy = BasicSchemaDefaults.PersonenAdminAccess)]
  [HttpDelete("{personId:int}", Name = "Delete")]
  [ProducesResponseType(StatusCodes.Status204NoContent, Type = typeof(PersonDataDto))]
  [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
  public async Task<IActionResult> Delete([FromRoute] int personId)
  {
    try
    {
      // base.TryValidateModel(person);
      await personenService.DeletePerson(personId);
      return NoContent();
    }
    catch (Exception ex)
    {
      return BadRequest(ex.Message);
    }
  }

}

public class QueryCommand
{
  public string Name { get; set; }
  public Dictionary<string, string> Parameter { get; set; }
}