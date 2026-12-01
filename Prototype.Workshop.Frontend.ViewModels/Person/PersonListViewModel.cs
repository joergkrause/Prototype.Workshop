using Prototype.Workshop.Frontend.ViewModels.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prototype.Workshop.Frontend.ViewModels.Person;

public sealed class PersonListViewModel : PersonViewModel
{
  [Hidden]
  public int Id { get; set; }


}
