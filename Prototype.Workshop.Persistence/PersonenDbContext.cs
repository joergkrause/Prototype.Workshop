using Microsoft.AspNetCore.Http.Json;
using Microsoft.EntityFrameworkCore;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.Persistence.Configurations;
using Prototype.Workshop.Persistence.Interceptor;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;

namespace Prototype.Workshop.Persistence;

public class PersonenDbContext : DbContext
{
  public PersonenDbContext(DbContextOptions<PersonenDbContext> options) : base(options)
  {
     
  }

  public DbSet<Person> Personen { get; set; }
  public DbSet<Termin> Termine { get; set; }

  // Query Filters
  private Expression<Func<TEntity, bool>> SoftDeleteFilter<TEntity>() where TEntity : EntityBase
  {
    return e => EF.Property<bool>(e, "IsDeleted") == false;
  }

  // Json Options
  private JsonSerializerOptions jsonOptions => new() { 
     DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
     PropertyNamingPolicy = JsonNamingPolicy.CamelCase
  };

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    // Variante 1 : Alle
    // modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
    // Variante 2 : Explizit
    modelBuilder.ApplyConfiguration(new PersonConfiguration());

    modelBuilder.Entity<Person>()
      .Property<bool>("IsDeleted")
      .HasColumnName("IsDeleted")
      .HasDefaultValue(false);

    modelBuilder.Entity<Person>().HasQueryFilter(SoftDeleteFilter<Person>());

    modelBuilder.ApplyConfiguration(new TerminConfiguration());

    modelBuilder.Entity<Termin>().Property(e => e.Properties)
      .HasConversion(
        v => JsonSerializer.Serialize(v, jsonOptions),
        v => v == null ? new Termin.PropertyBag() : JsonSerializer.Deserialize<Termin.PropertyBag>(v, jsonOptions)!)
      .HasColumnName("Properties");

  }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.AddInterceptors(new SoftDeleteInterceptor());

    base.OnConfiguring(optionsBuilder);
  }

  public override int SaveChanges()
  {
    throw new NotSupportedException();
  }

  public override int SaveChanges(bool acceptAllChangesOnSuccess)
  {
    throw new NotSupportedException();
  }

}
