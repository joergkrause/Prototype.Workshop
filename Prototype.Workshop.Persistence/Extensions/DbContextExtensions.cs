using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Prototype.Workshop.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Extensions.DependencyInjection;

public static class DbContextExtensions
{

  public static IServiceCollection AddDatabase(this IServiceCollection services, WebApplicationBuilder builder)
  {
    builder.Services.AddDbContext<PersonenDbContext>((sp, options) =>
    {
      var conf = sp.GetRequiredService<IConfiguration>();
      var cs = conf.GetConnectionString("PersonalDb");

      options.UseSqlServer(cs, sqlOptions =>
      {
        sqlOptions.CommandTimeout(90);
        sqlOptions.EnableRetryOnFailure();
        sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
      });
#if DEBUG
      var loggerFactory = LoggerFactory.Create(lf => lf.AddSimpleConsole(c => c.SingleLine = true));
      options.UseLoggerFactory(loggerFactory)
             .EnableSensitiveDataLogging()
             .EnableDetailedErrors();
#else
      var loggerFactory = LoggerFactory.Create(lf => lf.AddSimpleConsole(c => c.SingleLine = true));
      options.UseLoggerFactory(loggerFactory)
             ;
#endif

    }, ServiceLifetime.Scoped); // HTTP

    return services;
  }

}
