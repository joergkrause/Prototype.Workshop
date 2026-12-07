using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prototype.Workshop.Backend.DomainModels;

public interface ISoftDeletable;

// Entität = Aggregate Root
public class Person : EntityBase, ISoftDeletable
{
  public string PersonalNummer { get; set; } = default!;
  
  public string? Vorname { get; set; }

  public string Nachname { get; set; } = default!;

  public string Abteilung { get; set; } = default!;

  public DateTime EintrittsDatum { get; set; }

  public EmailAdresse Email { get; set; }

  public ICollection<Termin> Termine { get; set; } = []; // leer != null
}
