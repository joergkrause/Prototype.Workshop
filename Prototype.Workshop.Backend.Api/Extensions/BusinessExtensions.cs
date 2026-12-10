using Prototype.Workshop.Backend.Api.Controllers;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.Backend.Services;
using Prototype.Workshop.Backend.Services.Interfaces;
using Prototype.Workshop.Backend.TransferModels.Person;
using Prototype.Workshop.BusinessLogic;

namespace Microsoft.Extensions.DependencyInjection;

public static class BusinessExtensions
{
  public static IServiceCollection AddBusinessServices(this IServiceCollection services)
  {

    services.AddAutoMapper(config =>
    {
      config.CreateMap<PersonNewDto, Person>();
      config.CreateMap<PersonEditDto, Person>();
      config.CreateMap<Person, PersonListDto>();
      config.CreateMap<Person?, PersonListDto?>();
      config.CreateMap<Person, PersonDataDto>().ReverseMap();
      config.CreateMap<Person?, PersonDataDto?>().ReverseMap();

    }, typeof(PersonenManager).Assembly);
    services.AddScoped<IPersonenManager, PersonenManager>();
    services.AddScoped<IPersonenService, PersonenService>();

    return services;
  }
}
