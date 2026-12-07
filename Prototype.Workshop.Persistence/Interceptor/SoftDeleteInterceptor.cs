using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Prototype.Workshop.Backend.DomainModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype.Workshop.Persistence.Interceptor;

public class SoftDeleteInterceptor : SaveChangesInterceptor
{
  public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
  {
    if (eventData.Context is not null && eventData.Context.ChangeTracker is not null and ChangeTracker ct)
    {
      var entries = ct.Entries<ISoftDeletable>();
      foreach (var entry in entries)
      {
        switch (entry.State)
        {
          case EntityState.Added:
            entry.Property<bool>("IsDeleted").IsModified = true;
            entry.CurrentValues["IsDeleted"] = false;
            break;
          case EntityState.Deleted:
            entry.State = EntityState.Modified;
            entry.Property<bool>("IsDeleted").IsModified = true;
            entry.CurrentValues["IsDeleted"] = true;
            break;
        }
      }
    }
    return base.SavingChangesAsync(eventData, result, cancellationToken);
  }
}