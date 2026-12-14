using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prototype.Workshop.Backend.TransferModels.Person;

public sealed class PersonListDto
{
  public int Id { get; set; }
  public string Name { get; set; } = null!;

}
