using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Prototype.Workshop.Backend.DomainModels;

public interface ISoftDeletable;

public interface IAuditable;

public interface IAuditableColumns
{
  DateTime CreatedAt { get; set; }
  string CreatedBy { get; set; }
  DateTime? UpdatedAt { get; set; }
  string? UpdatedBy { get; set; }
}

// Entität = Aggregate Root
public class Person : EntityBase, ISoftDeletable, IAuditable
{
  public string PersonalNummer { get; set; } = default!;
  
  public string? Vorname { get; set; }

  public string Nachname { get; set; } = default!;

  public string Abteilung { get; set; } = default!;

  public DateTime EintrittsDatum { get; set; }

  public EmailAdresse Email { get; set; }

  public ICollection<Termin> Termine { get; set; } = []; // leer != null
}


//public class Student : Person
//{
//  public string MatrikelNummer { get; set; } = default!;
//}

//public class Rooms
//{
//  public string Name { get; set; }
//  public int Level { get; set; }
// }