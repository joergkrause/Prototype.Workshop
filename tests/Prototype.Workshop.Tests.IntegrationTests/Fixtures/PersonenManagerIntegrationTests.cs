using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.BusinessLogic;
using Prototype.Workshop.BusinessLogic.Exceptions;
using Prototype.Workshop.Persistence;
using Prototype.Workshop.Persistence.Security;
using Prototype.Workshop.Persistence.Services;

namespace Prototype.Workshop.Tests.IntegrationTests.Fixtures;

[TestClass]
[DoNotParallelize]
public sealed class PersonenManagerIntegrationTests
{
  private const string DefaultConnectionString =
  @"Data Source=(localdb)\PrototypeWorkshop;Initial Catalog=PersonalDb_IntegrationTests;Integrated Security=True;TrustServerCertificate=True";

  private const string TestUserName = "IntegrationTestUser";
  private static readonly DateTime FixedNow = new DateTime(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);

  private static ServiceProvider services = default!;

  [ClassInitialize]
  public static async Task ClassInit(TestContext context)
  {
    var connectionString = Environment.GetEnvironmentVariable("INTEGRATION_TEST_CONNECTION_STRING") ?? DefaultConnectionString;

    services = new ServiceCollection()
      .AddSingleton<ICurrentUser>(new TestCurrentUser(TestUserName, "User"))
      .AddSingleton<IDateTimeService>(new FixedDateTimeService(FixedNow))
      .AddDbContext<PersonenDbContext>(options => options.UseSqlServer(connectionString), ServiceLifetime.Scoped)
      .AddScoped<IPersonenManager, PersonenManager>()
      .BuildServiceProvider();

    await using var scope = services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<PersonenDbContext>();
    await dbContext.Database.EnsureDeletedAsync();
    await dbContext.Database.MigrateAsync();
  }

  [ClassCleanup]
  public static async Task ClassCleanup()
  {
    await using (var scope = services.CreateAsyncScope())
    {
      var dbContext = scope.ServiceProvider.GetRequiredService<PersonenDbContext>();
      await dbContext.Database.EnsureDeletedAsync();
    }
    await services.DisposeAsync();
  }

  [TestMethod]
  public async Task AddPerson_ValidPerson_PersistsWithIdAndAuditColumns()
  {
    var person = NewPerson();

    var (success, id) = await WithManager(m => m.AddPerson(person));

    Assert.IsTrue(success);
    Assert.AreNotEqual(0, id);

    await using var scope = services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<PersonenDbContext>();
    var stored = await dbContext.Personen
      .Where(p => p.Id == id)
      .Select(p => new
      {
        p.Nachname,
        Email = p.Email.Value,
        
        CreatedBy = EF.Property<string>(p, nameof(IAuditableColumns.CreatedBy)),
        CreatedAt = EF.Property<DateTime>(p, nameof(IAuditableColumns.CreatedAt)),
        UpdatedBy = EF.Property<string>(p, nameof(IAuditableColumns.UpdatedBy)),
        UpdatedAt = EF.Property<DateTime>(p, nameof(IAuditableColumns.UpdatedAt)),

        IsDeleted = EF.Property<bool>(p, "IsDeleted"),
      })
      .SingleAsync();

    Assert.AreEqual(person.Nachname, stored.Nachname);
    Assert.AreEqual(person.Email.Value, stored.Email);
    Assert.AreEqual(TestUserName, stored.CreatedBy);
    Assert.AreEqual(FixedNow, stored.CreatedAt);
    Assert.IsFalse(stored.IsDeleted);

  }

  [TestMethod]
  public async Task AddPerson_NachnameTooLong_ThrowsDatabaseException()
  {
    var person = NewPerson(new string('x', 101));

    await Assert.ThrowsExactlyAsync<DatabaseException>(() => WithManager(m => m.AddPerson(person)));

  }

  [TestMethod]
  public async Task GetById_ExistingPerson_ReturnsPerson()
  {
    var seededPerson = NewPerson();
    var id = await SeedAsync(seededPerson);

    var result = await WithManager(m => m.GetById(id));

    Assert.IsNotNull(result);
    Assert.AreEqual(seededPerson.Nachname, result.Nachname);
  }

  [TestMethod]
  [DataRow(int.MaxValue, DisplayName = "Max Int Id")]
  public async Task GetById_NonExistingPerson_ReturnsNull(int id)
  {
    var result = await WithManager(m => m.GetById(id));
    Assert.IsNull(result);
  }

  [TestMethod]
  [DataRow(-1, DisplayName = "Negative Id")]
  [DataRow(0, DisplayName = "Zero Id")]
  public async Task GetById_InvalidPersonId_ThrowsArgumentOutOfRangeException(int id)
  {
    await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(() => WithManager(m => m.GetById(id)));
  }

  [TestMethod]
  public async Task GetById_SoftDeletedPerson_ReturnsNull_ButRowStillExists()
  {
    var id = await SeedAsync(NewPerson());

    await using (var scope = services.CreateAsyncScope())
    {
      var db = scope.ServiceProvider.GetRequiredService<PersonenDbContext>();
      db.Personen.Remove((await db.Personen.FindAsync(id))!);
      await db.SaveChangesAsync();
    }

    var result = await WithManager(m => m.GetById(id));
    Assert.IsNull(result); // query filter hides it

    await using var verifyScope = services.CreateAsyncScope();
    var verifyDb = verifyScope.ServiceProvider.GetRequiredService<PersonenDbContext>();
    var isDeleted = await verifyDb.Personen
      .IgnoreQueryFilters()
      .Where(p => p.Id == id)
      .Select(p => EF.Property<bool>(p, "IsDeleted"))
      .SingleAsync();
    Assert.IsTrue(isDeleted); // soft delete, not physical delete
  }

  [TestMethod]
  public async Task GetPersonenByName_DifferentCase_FindsPerson()
  {
    var nachname = $"Müller-{Guid.NewGuid():N}";
    await SeedAsync(NewPerson(nachname));

    var result = await WithManager(m => m.GetPersonenByName(nachname.ToUpperInvariant()));

    Assert.HasCount(1, result);
    Assert.AreEqual(nachname, result[0].Nachname);
  }

  [TestMethod]
  public async Task Count_AfterAdd_IncreasesByOne()
  {
    var before = await WithManager(m => m.Count());
    await SeedAsync(NewPerson());

    var after = await WithManager(m => m.Count());

    Assert.AreEqual(before + 1, after);
  }

  [TestMethod]
  public async Task AddPerson_ThenGetById_InSameScope_ReturnsPerson()
  {
    // Same pattern as PersonenService.CreatePerson within one HTTP request
    await using var scope = services.CreateAsyncScope();
    var manager = scope.ServiceProvider.GetRequiredService<IPersonenManager>();

    var (_, id) = await manager.AddPerson(NewPerson());
    var result = await manager.GetById(id);

    Assert.IsNotNull(result);
  }

  private static async Task<T> WithManager<T>(Func<IPersonenManager, Task<T>> action)
  {
    await using var scope = services.CreateAsyncScope();
    return await action(scope.ServiceProvider.GetRequiredService<IPersonenManager>());
  }

  private static async Task<int> SeedAsync(Person person)
  {
    await using var scope = services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<PersonenDbContext>();
    db.Personen.Add(person);
    await db.SaveChangesAsync(); // sync SaveChanges is blocked in PersonenDbContext
    return person.Id;
  }

  private static Person NewPerson(string? nachname = null) => new()
  {
    PersonalNummer = "AB.12345",
    Vorname = "Max",
    Nachname = nachname ?? $"Test-{Guid.NewGuid():N}",
    Abteilung = "IT",
    EintrittsDatum = new DateTime(2020, 1, 1),
    Email = new EmailAdresse("max@example.com")
  };
}
