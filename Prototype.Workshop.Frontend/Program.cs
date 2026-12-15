using Fluxor;
using Microsoft.AspNetCore.Authentication;
using Prototype.Workshop.Client;
using Prototype.Workshop.Frontend.Components;
using Prototype.Workshop.Frontend.Components.Services;
using Prototype.Workshop.Frontend.ViewModels.Person;

var builder = WebApplication.CreateBuilder(args);

#if Local
builder.Services.AddBasicApiServices();
#else
builder.Services.AddApiServices();
#endif
builder.Services.AddSingleton<IPersonenService, PersonenService>();
builder.Services.AddAutoMapper(options =>
{
  options.CreateMap<PersonEditDto, PersonEditViewModel>().ReverseMap();
  options.CreateMap<PersonNewDto, PersonNewViewModel>().ReverseMap();
  options.CreateMap<PersonListDto, PersonListViewModel>();
  // ...

}, typeof(Program).Assembly);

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

app.MapGet("/login", (HttpContext context, string? returnUrl) =>
{
  var redirect = !string.IsNullOrEmpty(returnUrl) && Uri.IsWellFormedUriString(returnUrl, UriKind.Relative) ? returnUrl : "/";
  return Results.Challenge(new AuthenticationProperties() { RedirectUri = redirect }, ["OpenIdConnect"]);
});


app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
