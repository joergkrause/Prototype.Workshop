using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Prototype.Workshop.Backend.DomainModels;

// Aggregate Root
// Person => n Adressen => n Termine

public class Termin : EntityBase
{
  public DateTime Start { get; set; }
  public DateTime Ende { get; set; }

  // 1:n => 1:0..1
  public Person? Person { get; set; }

  public int? PersonId { get; set; }

  public int GetDauer() => (int) Math.Round((Ende - Start).TotalMinutes, 0);

  public PropertyBag Properties { get; set; } = new();

  [NotMapped]
  public string Name {
    get => Properties.Name;
    set => Properties.Name = value;
  }

  [NotMapped]
  public string? Beschreibung
  {
    get => Properties.Beschreibung;
    set => Properties.Beschreibung = value;
  }


  public class PropertyBag
  {
    [JsonPropertyName("name")]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("desc")]
    [StringLength(500)]
    public string? Beschreibung { get; set; } = null!;
    
  }

}