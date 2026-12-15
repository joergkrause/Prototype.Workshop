using System;
using System.Collections.Generic;
using System.Text;

namespace Prototype.Workshop.Persistence.Services;

public interface IDateTimeService
{
    DateTime UtcNow { get; }
}

public class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;
}

