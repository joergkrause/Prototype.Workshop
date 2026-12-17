using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Prototype.Workshop.Backend.DomainModels;
using Prototype.Workshop.Backend.Services;
using Prototype.Workshop.Backend.TransferModels.Person;
using Prototype.Workshop.BusinessLogic;
using Prototype.Workshop.BusinessLogic.Exceptions;
using System.ComponentModel.DataAnnotations;

namespace Prototype.Workshop.Tests.UnitTests
{
  [TestClass]
  public sealed class PersonServiceTests
  {
    private Mock<IPersonenManager> personenManagerMock;
    private Mock<IMapper> mapperMock;
    private PersonenService personenService;

    private readonly PersonNewDto newDto = new()
    {
      PersonalNummer = "AB.12345",
      Vorname = "Max",
      Nachname = "Mustermann",
      Abteilung = "IT"
    };

    private readonly Person mappedPerson = new()
    {
      PersonalNummer = "AB.12345",
      Vorname = "Max",
      Nachname = "Mustermann",
      Abteilung = "IT"
    };

    public PersonServiceTests()
    {
      personenManagerMock = new Mock<IPersonenManager>(MockBehavior.Strict);
      
      mapperMock = new Mock<IMapper>();
      mapperMock.Setup(m => m.Map<Person>(newDto)).Returns(mappedPerson);

      var services = new ServiceCollection()
        .AddSingleton(personenManagerMock.Object)
        .AddSingleton(mapperMock.Object)
        .BuildServiceProvider();

      personenService = new PersonenService(services);
    }

    [TestMethod()]
    public async Task PersonService_CreatePerson_Success()
    {
      // arrange
      const int newId = 42;
      var storedPerson = new Person { Id = newId, PersonalNummer = "AB.12345", Nachname = "Mustermann", Abteilung = "IT" };
      var expectedDto = new PersonDataDto { Id = newId, PersonalNummer = "AB.12345", Nachname = "Mustermann", Abteilung = "IT" };

      personenManagerMock
        .Setup(m => m.AddPerson(mappedPerson, It.IsAny<CancellationToken>()))
        .ReturnsAsync((true, newId));
      personenManagerMock
        .Setup(m => m.GetById(newId))
        .ReturnsAsync(storedPerson);

      mapperMock.Setup(m => m.Map<PersonDataDto>(storedPerson))
        .Returns(expectedDto);
      mapperMock.Setup(m => m.Map<Person>(newDto))
        .Returns(mappedPerson);
      // test
      var result = await personenService.CreatePerson(newDto);

      // assert
      Assert.AreSame(expectedDto, result);
      Assert.AreEqual(newId, result.Id);

      personenManagerMock.Verify(m => m.AddPerson(mappedPerson, It.IsAny<CancellationToken>()), Times.Once);
      personenManagerMock.Verify(m => m.GetById(newId), Times.Once);
    }

    [TestMethod()]
    public async Task PersonService_CreatePerson__ArgumentMissingThrowsNullException()
    {
      var ex = await Assert
        .ThrowsExactlyAsync<ArgumentNullException>(async () => await personenService.CreatePerson(null!));

      Assert.AreEqual("personDto", ex.ParamName);

      personenManagerMock.VerifyNoOtherCalls();
    }

    [TestMethod()]
    public async Task PersonService_CreatePerson_Fails()
    {
      personenManagerMock
        .Setup(m => m.AddPerson(mappedPerson, It.IsAny<CancellationToken>()))
        .ReturnsAsync((false, 0));

      await Assert.ThrowsExactlyAsync<InvalidOperationException>(
        () => personenService.CreatePerson(newDto)
        );

      personenManagerMock.Verify(m => m.GetById(It.IsAny<int>()), Times.Never);

    }

    [TestMethod]
    public async Task PersonService_CreatePerson_PersonNotFoundAfterInsert_Fails()
    {
      personenManagerMock
        .Setup(m => m.AddPerson(mappedPerson, It.IsAny<CancellationToken>()))
        .ReturnsAsync((true, 42));

      personenManagerMock
        .Setup(m => m.GetById(42))
        .ReturnsAsync((Person?)null);

      await Assert.ThrowsExactlyAsync<InvalidOperationException>(
          () => personenService.CreatePerson(newDto)
          );
    }

    [TestMethod]
    [DataRow(nameof(PersonNewDto.PersonalNummer), null, DisplayName = "PersonalNummer null")]
    [DataRow(nameof(PersonNewDto.PersonalNummer), "", DisplayName = "PersonalNummer empty")]
    [DataRow(nameof(PersonNewDto.PersonalNummer), "AB.123456789", DisplayName = "PersonalNummer > 10")]
    [DataRow(nameof(PersonNewDto.Nachname), null, DisplayName = "Nachname null")]
    [DataRow(nameof(PersonNewDto.Nachname), "", DisplayName = "Nachname empty")]
    [DataRow(nameof(PersonNewDto.Nachname), "   ", DisplayName = "Nachname whitespace")]
    [DataRow(nameof(PersonNewDto.Abteilung), "Forschung und Entwicklung", DisplayName = "Abteilung > 20")]
    public async Task PersonService_CreatePerson_ValidationFails_ThrowsException(string propertyName, string? invalidValue)
    {
      var invalidDto = new PersonNewDto
      {
        PersonalNummer = "AB.12345",
        Vorname = "Max",
        Nachname = "Mustermann",
        Abteilung = "IT"
      };
      typeof(PersonNewDto).GetProperty(propertyName)!.SetValue(invalidDto, invalidValue);

      var ex = await Assert.ThrowsExactlyAsync<ValidationException>(
          () => personenService.CreatePerson(invalidDto)
          );
      
      Assert.Contains(propertyName, ex.Message);
      personenManagerMock.VerifyNoOtherCalls();
    }

    [TestMethod]
    public async Task PersonService_CreatePerson_DatabaseExceptionNotHandled()
    {
      var validDto = new PersonNewDto
      {
        PersonalNummer = "AB.12345",
        Vorname = "Max",
        Nachname = "Mustermann",
        Abteilung = "IT"
      };

      // setup: manager throws exception
      personenManagerMock
        .Setup(m => m.AddPerson(It.IsAny<Person>(), It.IsAny<CancellationToken>()))
        .ThrowsAsync(new DatabaseException());

      // assert: receive managers exception 
      var ex = await Assert.ThrowsExactlyAsync<DatabaseException>(
          () => personenService.CreatePerson(validDto)
          );

    }

  }
}
