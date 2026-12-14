using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.BusinessLogic;
using Prototype.Workshop.Grpc.V1;

namespace Microsoft.Extensions.DependencyInjection;

public static class GrpcBusinessExtensions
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

    return services;
  }
}
