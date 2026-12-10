using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prototype.Workshop.Backend.TransferModels.Person;

public abstract class PersonDto
{

  [StringLength(10), Required]
  public virtual string PersonalNummer { get; set; } = default!;

  [StringLength(100)]
  public virtual string Vorname { get; set; } = String.Empty;

  [StringLength(100), Required]
  public virtual string Nachname { get; set; } = default!;

  [StringLength(20)]
  public virtual string Abteilung { get; set; } = default!;

}
