using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype.Workshop.Frontend.ViewModels;

public class PersonViewModel
{
  public string PersonalNummer { get; set; } = default!;

  public string Vorname { get; set; } = String.Empty;

  public string Nachname { get; set; } = default!;

  public string Abteilung { get; set; } = default!;

  public DateTime EintrittsDatum { get; set; }
}
