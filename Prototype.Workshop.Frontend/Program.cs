using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using Prototype.Workshop.Backend.Services;
using Prototype.Workshop.Backend.Services.Interfaces;
using Prototype.Workshop.Frontend.Components;

var builder = WebApplication.CreateBuilder(args);

//builder.Configuration
// builder.Services.AddAuthentication();
builder.Services.AddDatabase(builder);

builder.Services.AddScoped<IPersonenService, PersonenService>();

builder.Services
  .AddFluxor(configure => configure.ScanAssemblies(typeof(Prototype.Workshop.Frontend.Components.Features.Personen.Components.PersonenList).Assembly)
  .UseRouting()
  // .AddMiddleware<Fluxor.Blazor.Web.Middlewares.Routing.RoutingMiddleware>()
  );

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Error", createScopeForErrors: true);
  // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
  app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
