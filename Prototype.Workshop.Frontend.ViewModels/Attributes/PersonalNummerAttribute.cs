using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prototype.Workshop.Frontend.ViewModels.Attributes;

public class PersonalNummerAttribute : ValidationAttribute
{


  public override bool IsValid(object? value)
  {
    // AB.NNNNN
    var pn = value as string;
    if (string.IsNullOrEmpty(pn))
    {
      return false;
    }
    
    // AB.NNNNN
    if (!System.Text.RegularExpressions.Regex.IsMatch(pn, @"^[A-Z]{2}\.\d{5}$"))
    {
      return false;
    }

    return true;
  }

}
