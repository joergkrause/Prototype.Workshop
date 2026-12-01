using Fluxor;
using System;
using System.Collections.Generic;
using static Prototype.Workshop.Frontend.Components.Features.Personen.Stores.PersonActions;

namespace Prototype.Workshop.Frontend.Components.Features.Personen.Stores;

public static class PersonReducers
{
  // Variant 1: ReducerMethod with action parameter
  //[ReducerMethod]
  //public static PersonState ReduceLoadPersons(PersonState state, LoadPersonsAction action)
  //{
  //  return state with { IsLoading = true, ErrorMessages = [] };
  //}

  //[ReducerMethod]
  //public static PersonState ReduceLoadPersonsSuccess(PersonState state, LoadPersonsSuccessAction action)
  //{
  //  return state with { IsLoading = false, Items = action.Persons.AsQueryable() };
  //}

  //[ReducerMethod]
  //public static PersonState ReduceLoadPersonsFailure(PersonState state, LoadPersonsFailureAction action)
  //{
  //  return state with { IsLoading = false, ErrorMessages = [..state.ErrorMessages, action.ErrorMessage] };
  //}

  // Variant 2: Reducer mit generischen parameter

  [ReducerMethod]
  public static PersonState ReduceLoadPerson(PersonState state, IPersonAction action)
  {
    return action switch
    {
      LoadPersonsAction => state with { IsLoading = true, EmptyResult = false, ErrorMessages = [] },
      LoadPersonsSuccessAction loadPersonsSuccessAction => state with { IsLoading = false, Items = loadPersonsSuccessAction.Persons.AsQueryable() },
      LoadPersonsEmptyResultAction => state with { IsLoading = false, EmptyResult = true },
      LoadPersonsFailureAction loadPersonsFailureAction => state with { IsLoading = false, ErrorMessages = [.. state.ErrorMessages, loadPersonsFailureAction.ErrorMessage] },

      LoadPersonAction => state with { IsLoading = true, EmptyResult = false, ErrorMessages = [] },
      LoadPersonSuccessAction loadPersonSuccessAction => state with { IsLoading = false, CurrentItem = loadPersonSuccessAction.Person },
      LoadPersonFailureAction loadPersonFailureAction => state with { IsLoading = false, ErrorMessages = [.. state.ErrorMessages, loadPersonFailureAction.ErrorMessage] },

      SetDebuggerAction setDebuggerAction => state with { Debugger = setDebuggerAction.Debugger },
      _ => state
    };
  }

}