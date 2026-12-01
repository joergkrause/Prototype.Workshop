using Fluxor;
using Prototype.Workshop.Frontend.ViewModels.Person;
using System.Reflection.Metadata;

namespace Prototype.Workshop.Frontend.Components.Features.Personen.Stores;

[FeatureState(CreateInitialStateMethodName = nameof(CreateInitialState))]
public record PersonState
  (
    int EditId,    
    bool Debugger,    
    IQueryable<PersonListViewModel> Items,
    PersonEditViewModel? CurrentItem,
    bool EmptyResult = false
  ) : BaseState([])
{
  private static PersonState CreateInitialState() => new(0, false, new List<PersonListViewModel>().AsQueryable(), null);
}

[FeatureState(CreateInitialStateMethodName = nameof(CreateInitialState))]
public record BaseState
  (    
    IEnumerable<string> ErrorMessages
  )
{
  public bool Alert => ErrorMessages.Any();
  private int IsLoadingCount { get; set; }
  public bool IsLoading
  {
    get => IsLoadingCount > 0;
    set => IsLoadingCount = value ? IsLoadingCount + 1 : Math.Max(0, IsLoadingCount - 1);
  }

  private static BaseState CreateInitialState() => new ([]);
}