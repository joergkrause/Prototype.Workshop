using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Prototype.Workshop.Frontend.Components.Features.Personen.Stores;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype.Workshop.Frontend.Components.Flux;

public abstract class FluxBaseComponent<TState> : FluxorComponent
  where TState : BaseState
{
  [Inject]
  public IState<TState> State { get; set; } = default!;

  [Inject]
  public IDispatcher Dispatcher { get; set; } = default!;

}
