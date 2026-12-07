using System.Net.Mail;

namespace Prototype.Workshop.Backend.DomainModels;

// ValueObject => ComplexType / OwnedBy
public /* sealed record */ class EmailAdresse : ValueObject
{
  public const int MaxLength = 254;

  public EmailAdresse(string value)
  {
    ArgumentNullException.ThrowIfNullOrWhiteSpace(value, "value");
    var trimmed = value.Trim();
    if (trimmed.Length > MaxLength)
    {
      throw new ArgumentOutOfRangeException(nameof(value));
    }
    if (MailAddress.TryCreate(trimmed, out var parsed))
    {
      if (parsed.Address != trimmed)
      {
        throw new ArgumentException("Email incorrect", nameof(parsed));
      }
      Value = trimmed;
    }
    
  }

  public override string ToString() => Value;

}
