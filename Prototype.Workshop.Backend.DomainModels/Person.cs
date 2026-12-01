using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype.Workshop.Backend.DomainModels;

public class Person : EntityBase
{
  public string PersonalNummer { get; set; } = default!;

  public string? Vorname { get; set; }

  public string Nachname { get; set; } = default!;

  public string Abteilung { get; set; } = default!;

  public DateTime EintrittsDatum { get; set; }
}