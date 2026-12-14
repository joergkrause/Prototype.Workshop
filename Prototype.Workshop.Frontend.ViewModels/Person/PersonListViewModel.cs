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


}

public sealed class PersonListViewModel
{
  [Hidden]
  public int Id { get; set; }

  [Display(Name = "Person")]
  public string Name { get; set; } = string.Empty;
}
