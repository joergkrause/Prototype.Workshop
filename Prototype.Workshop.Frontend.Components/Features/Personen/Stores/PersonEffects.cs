using Fluxor;
using Prototype.Workshop.Frontend.Components.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static Prototype.Workshop.Frontend.Components.Features.Personen.Stores.PersonActions;

namespace Prototype.Workshop.Frontend.Components.Features.Personen.Stores;

public class PersonEffects(IPersonenService personenService)
{

  [EffectMethod]
  public async Task HandleLoadPersonsAction(LoadPersonsAction action, IDispatcher dispatcher)
  {
    try
    {
      var persons = await personenService.GetAllPersonen();
      dispatcher.Dispatch(LoadPersonsSuccess(persons));
    }
    catch (Exception ex)
    {
      dispatcher.Dispatch(LoadPersonsFailure(ex.Message));
    }
  }

  [EffectMethod]
  public async Task HandleLoadPersonAction(LoadPersonAction action, IDispatcher dispatcher)
  {
    try
    {
      var person = await personenService.GetPersonById(action.PersonId);
      // Variante 1
      // if (person == null) throw new ArgumentOutOfRangeException(nameof(LoadPersonAction.PersonId));
      // Variante 2
      if (person == null)
      {
        dispatcher.Dispatch(LoadPersonsEmptyResult());
        return;
      }
      dispatcher.Dispatch(LoadPersonSuccess(person));
    }
    catch (Exception ex)
    {
      dispatcher.Dispatch(LoadPersonFailure(ex.Message));
    }
  }

}
