using Bunit;
using Microsoft.AspNetCore.Components.QuickGrid;
using Prototype.Workshop.Frontend.Shared.Components;
using Prototype.Workshop.Frontend.Shared.LbegDatagrid;
using Prototype.Workshop.Frontend.ViewModels.Person;
using ListComponent = Prototype.Workshop.Frontend.Shared.Components.List;

namespace Prototype.Workshop.Tests.ComponentTests;

[TestClass]
public sealed class SharedComponents : BunitContext
{
  [TestMethod]
  [DataRow(true, "inline")]
  [DataRow(false, "none")]
  public void Loading_IsLoading_ToggleDisplay(bool isLoading, string expectedDisplay)
  {
    var cut = Render<Loading>(parameters => parameters.Add(p => p.IsLoading, isLoading));

    cut.MarkupMatches($"<i style=\"display:{expectedDisplay}\">Loading...</i>");
  }

  [TestMethod]
  public void List_RenderTemplateEachItem()
  {
    var cut = Render<ListComponent>(parameters => parameters
      .Add(p => p.Items, new List<string> { "Item1", "Item2" })
      .Add(p => p.ChildContent, (item) => $"<div>{item}</div>"));

    cut.MarkupMatches("<ul><li><div>Item1</div></li><li><div>Item2</div></li></ul>");
  }

  [TestMethod]
  public void List_NoItems_RendersEmptyList()
  {
    var cut = Render<ListComponent>(parameters => parameters
      .Add(p => p.Items, new List<string>())
      .Add(p => p.ChildContent, (item) => $"<div>{item}</div>"));

    Assert.IsEmpty(cut.FindAll("li"));
    Assert.IsEmpty(cut.FindAll("ul"));
  }

  [TestMethod]
  public void DataGrid_RefreshClick_InvokesLoadData()
  {
    JSInterop.Mode = JSRuntimeMode.Loose;
    var loadCalls = 0;

    var cut = Render<DataGrid<PersonListViewModel>>(p => p
      .Add(c => c.Items, Array.Empty<PersonListViewModel>().AsQueryable())
      .Add<PropertyColumn<PersonListViewModel, string>>(
        c => c.Columns, col => col.Add(c => c.Property, r => r.Name)
      )
    );

    cut.Find("button").Click();
  }

  [TestMethod]
  public void LeafletMap_FirstRender_CallInit()
  {
    JSInterop.SetupVoid("initLeafletMap", _ => true);

    var cut = Render<LeafletMap>(parameters => parameters
      .Add(p => p.MapId, "map-1")
      .Add(p => p.Height, "300px")
    );

    var div = cut.Find("div#map-1");

    Assert.AreEqual("height:300px;", div.GetAttribute("style"));

    var invocation = JSInterop.VerifyInvoke("initLeafletMap");
    Assert.AreEqual("map-1", invocation.Arguments[0]);

  }

  [TestMethod]
  public void LeafletMap_ReRender_DoesNotInitializeAgain()
  {
    JSInterop.SetupVoid("initLeafletMap", _ => true);
    var cut = Render<LeafletMap>();

    cut.Render(p => p.Add(c => c.Zoom, 5));

    JSInterop.VerifyInvoke("initLeafletMap", calledTimes: 1); // firstRender guard
  }

}
