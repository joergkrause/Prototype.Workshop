using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prototype.Workshop.Backend.DomainModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Prototype.Workshop.Persistence.Configurations;

internal sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
  public void Configure(EntityTypeBuilder<Person> builder)
  {
    builder.ToTable("Personen", "dbo");

    builder.HasKey(x => x.Id);
    builder.Property(x => x.Id).ValueGeneratedOnAdd();

    builder.Property(x => x.Vorname)
           .HasMaxLength(100);

    builder.Property(x => x.Nachname)
           .HasMaxLength(100)
           .IsRequired();

    builder.Property(x => x.Abteilung)
           .HasMaxLength(50)
           .IsRequired();

    builder.Property(x => x.Email)
           .HasConversion(
                email => email.Value,
                value => new EmailAdresse(value)
           )
           .HasColumnName("Email")
           .HasMaxLength(EmailAdresse.MaxLength)
           .IsRequired();

    builder.HasMany(x => x.Termine)
           .WithOne(x => x.Person)
           .HasForeignKey(x => x.PersonId)
           .OnDelete(DeleteBehavior.Cascade);

  }
}
