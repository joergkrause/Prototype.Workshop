using Prototype.Workshop.Frontend.ViewModels.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prototype.Workshop.Frontend.ViewModels.Person;

public abstract class PersonViewModel
{

  [Display(Name = "Personalnummer")]
  [StringLength(10), Required, PersonalNummer]
  public virtual string PersonalNummer { get; set; } = default!;

  [Display(Name = "Vorname")]
  [StringLength(100)]
  public virtual string Vorname { get; set; } = String.Empty;

  [Display(Name = "Familienname")]
  [StringLength(100), Required]
  public virtual string Nachname { get; set; } = default!;

  [Display(Name = "Abteilung")]
  [StringLength(20)]
  public virtual string Abteilung { get; set; } = default!;

  public DateTime Geburtsdatum { get; set; }

  public virtual int Alter => Geburtsdatum == DateTime.MinValue ? 0 : DateTime.Now.Year - Geburtsdatum.Year;

  public virtual bool HatIndenNaechsten7TagenGeburtstag()
  {
    return Geburtsdatum != DateTime.MinValue && (Geburtsdatum.Month == DateTime.Now.Month && Geburtsdatum.Day >= DateTime.Now.Day && Geburtsdatum.Day <= DateTime.Now.AddDays(7).Day);
  }

}
