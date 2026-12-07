using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prototype.Workshop.Backend.DomainModels;

namespace Prototype.Workshop.Persistence.Configurations;

internal sealed class TerminConfiguration : IEntityTypeConfiguration<Termin>
{
  public void Configure(EntityTypeBuilder<Termin> builder)
  {
    builder.ToTable("Termine", "dbo");

    builder.HasKey(x => x.Id);
    builder.Property(x => x.Id).ValueGeneratedOnAdd();

    builder.Property(x => x.Start)
      .HasColumnName("Anfang")
      .HasColumnType("datetime2");

    builder.Property(x => x.Ende)
      .HasColumnName("Ende")
      .HasColumnType("datetime2");
  }
}