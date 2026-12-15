using Prototype.Workshop.Backend.Api.Security;
using Prototype.Workshop.Persistence.Security;
using Prototype.Workshop.Persistence.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDatabase(builder);
builder.Services.AddServiceAuthentication();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
builder.Services.AddSingleton<IDateTimeService, DateTimeService>();

builder.Services.AddBusinessServices();
builder.Services.AddControllers(options =>
{
  options.ReturnHttpNotAcceptable = true;
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApiConfiguration();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
  app.UseSwaggerUI(options =>
  {
    options.SwaggerEndpoint("/openapi/v1.json", "Workshop API v1");
  });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// ?

app.MapControllers(); //.RequireAuthorization();

app.Run();
