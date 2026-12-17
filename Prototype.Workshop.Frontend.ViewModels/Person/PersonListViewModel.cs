using Prototype.Workshop.Frontend.ViewModels.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prototype.Workshop.Frontend.ViewModels.Person;

public sealed class PersonShowAllViewModel : PersonViewModel
{
  [Hidden]
  public int Id { get; set; }

  public override bool HatIndenNaechsten7TagenGeburtstag()
  {
    return Geburtsdatum != DateTime.MinValue && (Geburtsdatum.Month == DateTime.Now.Month && Geburtsdatum.Day >= DateTime.Now.Day && Geburtsdatum.Day <= DateTime.Now.AddDays(14).Day);
  }

}

public sealed class PersonListViewModel
{
  [Hidden]
  public int Id { get; set; }

  [Display(Name = "Person")]
  public string Name { get; set; } = string.Empty;
}
