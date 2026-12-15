using Fluxor;
using Prototype.Workshop.Client;
using Prototype.Workshop.Frontend.Components;
using Prototype.Workshop.Frontend.Components.Services;
using Prototype.Workshop.Frontend.ViewModels.Person;

var builder = WebApplication.CreateBuilder(args);

#if Local
builder.Services.AddBasicApiServices();
#else
builder.Services.AddFrontendAuthentication(builder.Configuration);
builder.Services.AddApiServices();
#endif
// Scoped: API clients carry the token of the current user (one scope per circuit).
builder.Services.AddScoped<IPersonenService, PersonenService>();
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

#if !Local
app.UseAuthentication();
app.UseAuthorization();
#endif
app.UseAntiforgery();

app.MapStaticAssets();

#if !Local
app.MapAuthenticationEndpoints();
#endif

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
