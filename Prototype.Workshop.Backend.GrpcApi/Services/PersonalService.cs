using AutoMapper;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Prototype.Workshop.BusinessLogic;
using Prototype.Workshop.Grpc.V1;

namespace Prototype.Workshop.Backend.GrpcApi.Services;

public class PersonenService(ILogger<PersonenService> logger, PersonenManager personenManager, IMapper mapper) : Prototype.Workshop.Grpc.V1.PersonenService.PersonenServiceBase
{
  public override async Task<CountResponse> Count(Empty request, ServerCallContext context)
  {
    var response = new CountResponse();
    response.Count = await personenManager.Count();

    return response;
  }

  public override async Task<PersonListResponse> All(Empty request, ServerCallContext context)
  {
    var allResponse = new PersonListResponse();
    var personen = await personenManager.GetAllPersonen();
    allResponse.Persons.AddRange(mapper.Map<IList<PersonListDto>>(personen));

    return allResponse;
  }

  public override Task<PersonEditDto> ById(PersonIdRequest request, ServerCallContext context)
  {
    return base.ById(request, context);
  }

  public override Task<PersonDataListResponse> ByName(SearchRequest request, ServerCallContext context)
  {
    return base.ByName(request, context);
  }

  public override Task<Empty> ByQuery(QueryCommand request, ServerCallContext context)
  {
    return base.ByQuery(request, context);
  }

  public override Task<PersonDataDto> Create(PersonNewDto request, ServerCallContext context)
  {
    return base.Create(request, context);
  }

  public override Task<Empty> Delete(PersonIdRequest request, ServerCallContext context)
  {
    return base.Delete(request, context);
  }

  public override Task<PersonDataDto> Update(UpdatePersonRequest request, ServerCallContext context)
  {
    return base.Update(request, context);
  }
}
