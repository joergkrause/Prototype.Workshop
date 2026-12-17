using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.Persistence.Security;
using Prototype.Workshop.Persistence.Services;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace Prototype.Workshop.Persistence.Interceptor;

public class AuditInterceptor(ICurrentUser currentUser, IDateTimeService dateTimeService) : SaveChangesInterceptor
{
  public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
  {
    if (eventData.Context is not null && eventData.Context.ChangeTracker is not null and ChangeTracker ct)
    {
      var entries = ct.Entries<IAuditable>();
      foreach (var entry in entries)
      {
        switch (entry.State)
        {
          case EntityState.Added:
            entry.Property<DateTime>(nameof(IAuditableColumns.CreatedAt)).IsModified = true;
            entry.CurrentValues[nameof(IAuditableColumns.CreatedAt)] = dateTimeService.UtcNow;

            entry.Property<string>(nameof(IAuditableColumns.CreatedBy)).IsModified = true;
            entry.CurrentValues[nameof(IAuditableColumns.CreatedBy)] = currentUser.UserName;
            break;
          case EntityState.Modified:
            entry.Property<DateTime>(nameof(IAuditableColumns.UpdatedAt)).IsModified = true;
            entry.CurrentValues[nameof(IAuditableColumns.UpdatedAt)] = dateTimeService.UtcNow;

            entry.Property<string>(nameof(IAuditableColumns.UpdatedBy)).IsModified = true;
            entry.CurrentValues[nameof(IAuditableColumns.UpdatedBy)] = currentUser.UserName;
            break;
        }
      }
    }
    return base.SavingChangesAsync(eventData, result, cancellationToken);
  }
}
