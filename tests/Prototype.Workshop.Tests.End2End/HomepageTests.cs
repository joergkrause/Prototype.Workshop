using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;
using System.Runtime.InteropServices;

namespace Prototype.Workshop.Tests.End2End;

[TestClass]
public sealed class HomepageTests : PageTest
{

  public override BrowserNewContextOptions ContextOptions()
  {
    return new BrowserNewContextOptions
    {
      BaseURL = "https://localhost:7272",
      IgnoreHTTPSErrors = true      
    };
  }


  [TestMethod]
  public async Task Homepage_ShowsWelcomeMessage() 
  {
    await Page.GotoAsync("/");

    await Expect(Page).ToHaveTitleAsync("Vorsorgedatenbank - Startseite");

    await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Vorsorgedatenbank", Exact = true })).ToBeVisibleAsync();

    await Expect(Page.GetByText("Willkommen bei der Vorsorgedatenbank des LBEG")).ToBeVisibleAsync();
  }

  [TestMethod]
  public async Task Homepage_MapLink_OpensMapPage()
  {
    await Page.GotoAsync("/");

    var mapCard = Page.Locator(".card").Filter(new() { HasText = "Karten Demo" });

    await mapCard.GetByRole(AriaRole.Link, new() { Name = "zur Übersicht" }).ClickAsync();

    await Expect(Page).ToHaveURLAsync("**/map");

    await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Karten Demo", Exact = true })).ToBeVisibleAsync();

  }

}
