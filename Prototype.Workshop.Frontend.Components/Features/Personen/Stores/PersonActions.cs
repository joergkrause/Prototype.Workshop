using Prototype.Workshop.Frontend.ViewModels.Person;

namespace Prototype.Workshop.Frontend.Components.Features.Personen.Stores;

public static class PersonActions
{
  #region Load
  public record LoadPersonsAction() : IPersonAction;
  public record LoadPersonsSuccessAction(IEnumerable<PersonListViewModel> Persons) : IPersonAction;
  public record LoadPersonsEmptyResultAction() : IPersonAction;
  public record LoadPersonsFailureAction(string ErrorMessage) : IPersonAction;

  public record LoadPersonAction(int PersonId) : IPersonAction;
  public record LoadPersonSuccessAction(PersonEditViewModel Person) : IPersonAction;
  public record LoadPersonFailureAction(string ErrorMessage) : IPersonAction;
  #endregion

  #region Create
  public record CreatePersonAction(PersonNewViewModel Person) : IPersonAction;
  public record CreatePersonSuccessAction() : IPersonAction;
  public record CreatePersonFailureAction(string ErrorMessage) : IPersonAction;
  #endregion

  public record SetDebuggerAction(bool Debugger) : IAction;

  #region Convenience Actions
  // nur weil es bequem ist, die Actions hier zu erstellen.
  public static LoadPersonsAction LoadPersons() => new ();
  public static LoadPersonsSuccessAction LoadPersonsSuccess (IEnumerable<PersonListViewModel> persons) => new(persons);
  public static LoadPersonsEmptyResultAction LoadPersonsEmptyResult() => new();
  public static LoadPersonsFailureAction LoadPersonsFailure(string errorMessage) => new(errorMessage);

  public static LoadPersonAction LoadPerson(int personId) => new(personId);
  public static LoadPersonSuccessAction LoadPersonSuccess(PersonEditViewModel person) => new(person);
  public static LoadPersonFailureAction LoadPersonFailure(string errorMessage) => new(errorMessage);

  public static CreatePersonAction CreatePerson(PersonNewViewModel person) => new(person);
  public static CreatePersonSuccessAction CreatePersonSuccess() => new();
  public static CreatePersonFailureAction CreatePersonFailure(string errorMessage) => new(errorMessage);


  public static SetDebuggerAction SetDebugger(bool debugger) => new(debugger);

  #endregion
}
