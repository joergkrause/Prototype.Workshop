using Prototype.Workshop.Persistence.Services;

namespace Prototype.Workshop.Tests.IntegrationTests.Fixtures
{
  internal class FixedDateTimeService(DateTime utcNow) : IDateTimeService
  {
    public DateTime UtcNow => utcNow;
  }
}