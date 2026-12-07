namespace Prototype.Workshop.Backend.DomainModels;

public abstract class ValueObject
{
  public string Value { get; protected set; } = default!;
}
