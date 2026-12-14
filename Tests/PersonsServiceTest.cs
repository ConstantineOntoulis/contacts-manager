using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using Serilog;
using Exceptions;
using ServiceContracts;
using Entities;
using EntityFrameworkCoreMock;
using Microsoft.EntityFrameworkCore;
using ServiceContracts.DTO.CountryDTO;
using ServiceContracts.DTO.PersonDTO;
using ServiceContracts.Enums;
using Services;
using Xunit.Abstractions;
using AutoFixture;
using FluentAssertions;
using Moq;
using RepositoryContracts;

namespace Tests;

public class PersonsServiceTest
{
    //private fields
    private readonly IPersonsGetterService _personsGetterService;
    //private readonly ICountriesService _countriesService;
    private readonly IPersonsAdderService _personsAdderService;
    private readonly IPersonsSorterService _personsSorterService;
    private readonly IPersonsUpdaterService _personsUpdaterService;
    private readonly IPersonsDeleterService _personsDeleterService;

    private readonly Mock<IPersonsRepository> _personsRepositoryMock;
    private readonly IPersonsRepository _personsRepository;

    private readonly ITestOutputHelper _testOutputHelper;
    private readonly IFixture _fixture;

    //constructor
    public PersonsServiceTest(ITestOutputHelper testOutputHelper)
    {
        _fixture = new Fixture();
        _personsRepositoryMock = new Mock<IPersonsRepository>();
        _personsRepository = _personsRepositoryMock.Object;

        //var countriesInitialData = new List<Country>() { };
        //var personsInitialData = new List<Person>() { };

        //DbContextMock<ApplicationDbContext> dbContextMock = new DbContextMock<ApplicationDbContext>(
        //new DbContextOptionsBuilder<ApplicationDbContext>().Options);

        //ApplicationDbContext dbContext = dbContextMock.Object;

        //dbContextMock.CreateDbSetMock(temp => temp.Countries, countriesInitialData);
        //dbContextMock.CreateDbSetMock(temp => temp.Persons, personsInitialData);

        //_countriesService = new CountriesService(null);
        var diagnosticContextMock = new Mock<IDiagnosticContext>();
        var loggerMock = new Mock<ILogger<PersonsGetterService>>();
        var adderLoggerMock = new Mock<ILogger<PersonsAdderService>>();
        var sorterLoggerMock = new Mock<ILogger<PersonsSorterService>>();
        var updaterLoggerMock = new Mock<ILogger<PersonsUpdaterService>>();
        var deleterLoggerMock = new Mock<ILogger<PersonsDeleterService>>();

        _personsGetterService = new PersonsGetterService(_personsRepository, loggerMock.Object, diagnosticContextMock.Object);
        _personsAdderService = new PersonsAdderService(_personsRepository, adderLoggerMock.Object, diagnosticContextMock.Object);
        _personsSorterService = new PersonsSorterService(_personsRepository, sorterLoggerMock.Object, diagnosticContextMock.Object);
        _personsUpdaterService = new PersonsUpdaterService(_personsRepository, updaterLoggerMock.Object, diagnosticContextMock.Object);
        _personsDeleterService = new PersonsDeleterService(_personsRepository, deleterLoggerMock.Object, diagnosticContextMock.Object);
        _testOutputHelper = testOutputHelper;
    }

    #region AddPerson

    //When we supply null value as PersonAddRequest, it should throw ArgumentNullException
    [Fact]
    public async Task AddPerson_NullPerson_ToBeArgumentNullException()
    {
        //Arrange
        PersonAddRequest? personAddRequest = null;

        //Assert
        Func<Task> action = async () =>
        {
            //Act
            await _personsAdderService.AddPerson(personAddRequest!);
        };

        await action.Should().ThrowAsync<ArgumentNullException>();

        /*
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            //Act
            await _personsService.AddPerson(personAddRequest);
        });
        */
    }

    //When we supply null value as PersonName, it should throw ArgumentNullException
    [Fact]
    public async Task AddPerson_PersonNameIsNull_ToBeArgumentException()
    {
        //Arrange
        PersonAddRequest? personAddRequest = _fixture.Build<PersonAddRequest>()
            .With(temp => temp.PersonName, null as string)
            .Create();

        Person person = personAddRequest.ToPerson();

        //When PersonsRepository.AddPerson is called, it has to return the same "person" object
        _personsRepositoryMock.Setup(temp => temp.AddPerson(It.IsAny<Person>()))
            .ReturnsAsync(person);

        //Assert
        Func<Task> action = async () =>
        {
            //Act
            await _personsAdderService.AddPerson(personAddRequest);
        };

        await action.Should().ThrowAsync<ArgumentException>();
    }

    //when we supply proper person details, it should insert the person into the persons' list; and
    //it should return an object of PersonResponse, which includes with the newly generated person id

    [Fact]
    public async Task AddPerson_FullPersonDetails_ToBeSuccessful()
    {
        //Arrange

        //With AutoFixture
        PersonAddRequest? personAddRequest = _fixture.Build<PersonAddRequest>()
            .With(temp => temp.Email, "someone@example.com")
            .Create();

        Person person = personAddRequest.ToPerson();
        PersonResponse person_response_expected = person.ToPersonResponse();

        //If we supply any argument value to the AddPerson method, it should return the same value
        _personsRepositoryMock.Setup(temp => temp.AddPerson(It.IsAny<Person>()))
            .ReturnsAsync(person);

        //Without AutoFixture
        /*
        PersonAddRequest? personAddRequest = new PersonAddRequest()
        {
            PersonName = "Josh",
            Email = "person@example.com",
            Address = "Sample Address",
            CountryID = Guid.NewGuid(),
            Gender = ServiceContracts.Enums.GenderOptions.Male,
            DateOfBirth = DateTime.Parse("2000-01-01"),
            ReceiveNewsLetters = true
        };
        */

        //Act
        //PersonResponse personResponse = await _personsService.AddPerson(personAddRequest);
        PersonResponse person_response_from_add = await _personsAdderService.AddPerson(personAddRequest);
        person_response_expected.PersonID = person_response_from_add.PersonID;
        //List<PersonResponse> persons_from_GetAllPersons = await _personsService.GetAllPersons();


        //Assert
        //Assert.True(personResponse.PersonID != Guid.Empty);
        //personResponse.PersonID.Should().NotBe(Guid.Empty);
        person_response_from_add.PersonID.Should().NotBe(Guid.Empty);
        person_response_from_add.Should().Be(person_response_expected);
        //Assert.Contains(personResponse, persons_from_GetAllPersons);
        //persons_from_GetAllPersons.Should().Contain(personResponse);
    }

    #endregion

    #region GetPersonByPersonID

    //If we supply null as PersonID, it should return null as PersonResponse
    [Fact]
    public async Task GetPersonByPersonID_NullPersonID_ToBeNull()
    {
        //Arrange
        Guid? personID = null;

        //Act
        PersonResponse? person_response_from_get = await _personsGetterService.GetPersonByPersonID(personID);

        //Assert
        //Assert.Null(person_response_from_get);
        person_response_from_get.Should().BeNull();
    }

    //If we supply a valid person id, it should return the valid person details as PersonResponse Object
    [Fact]
    public async Task GetPersonByPersonID_WithPersonID_ToBeSuccessful()
    {
        //Arrange
        //CountryAddRequest country_request = _fixture.Create<CountryAddRequest>();

        //CountryResponse country_response = await _countriesService.AddCountry(country_request);

        Person person = _fixture.Build<Person>()
            .With(temp => temp.Email, "email@sample.com")
            .With(temp => temp.Country, null as Country) //this was creating a circular error
            .Create();

        PersonResponse? person_reponse_expected = person.ToPersonResponse();

        //PersonResponse person_response_from_add = await _personsService.AddPerson(person);

        //Mocking the GetPersonByPersonID
        _personsRepositoryMock.Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid?>()))
            .ReturnsAsync(person);
        //Act
        PersonResponse? person_response_from_get = await _personsGetterService.GetPersonByPersonID(person.PersonID);

        //Assert.Equal(person_response_from_add, person_response_from_get);

        person_response_from_get.Should().Be(person_reponse_expected);
    }

    #endregion

    #region GetAllPersons

    //The GetAllPersons() should return an empty list by default

    [Fact]
    public async Task GetAllPersons_ToBeEmptyList()
    {
        //Arrange
        var persons = new List<Person>();

        _personsRepositoryMock.Setup(temp => temp.GetAllPersons())
            .ReturnsAsync(persons);

        //Act
        List<PersonResponse> persons_from_get = await _personsGetterService.GetAllPersons();

        //Assert
        persons_from_get.Should().BeEmpty();
    }

    //First, we will add few persons; and then when we call GetAllPersons(), it should return the same persons that were added
    [Fact]
    public async Task GetPeopleList_WithFewPersons_ToBeSuccessful()
    {
        //CountryAddRequest countryRequest1 = _fixture.Create<CountryAddRequest>();
        //CountryAddRequest countryRequest2 = _fixture.Create<CountryAddRequest>();


        //CountryResponse countryResponse1 = await _countriesService.AddCountry(countryRequest1);
        //CountryResponse countryResponse2 = await _countriesService.AddCountry(countryRequest2);

        List<Person> persons = new List<Person>()
        {
            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone1@example.com")
                .With(temp => temp.Country, null as Country)
                .Create(),

            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone2@example.com")
                .With(temp => temp.Country, null as Country)
                .Create(),

            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone3@example.com")
                .With(temp => temp.Country, null as Country)
                .Create()
        };

        List<PersonResponse> person_response_list_expected = persons.Select(temp => temp.ToPersonResponse()).ToList();

        //print person_response_list_from_add
        _testOutputHelper.WriteLine("Expected: ");
        foreach (PersonResponse person_response_from_add in person_response_list_expected)
        {
            _testOutputHelper.WriteLine(person_response_from_add.ToString());
        }

        _personsRepositoryMock.Setup(temp => temp.GetAllPersons())
            .ReturnsAsync(persons);

        //Act
        List<PersonResponse> persons_list_from_search =
            await _personsGetterService.GetAllPersons();

        //print person_response_list_from_add
        _testOutputHelper.WriteLine("Actual: ");
        foreach (PersonResponse person_response_from_get in persons_list_from_search)
        {
            _testOutputHelper.WriteLine(person_response_from_get.ToString());
        }

        //Assert
        /*foreach (PersonResponse added in responseList)
        {
            Assert.Contains(added, updatedList);
        }
        */
        persons_list_from_search.Should().BeEquivalentTo(person_response_list_expected);
    }

    #endregion

    #region GetFilteredPersons

    //If the search text is empty and search by is "PersonName", it should return all people
    [Fact]
    public async Task GetFilteredPersons_EmptySearchText_ToBeSuccessful()
    {
        /*
        CountryAddRequest countryRequest1 = _fixture.Create<CountryAddRequest>();
        CountryAddRequest countryRequest2 = _fixture.Create<CountryAddRequest>();

        CountryResponse countryResponse1 = await _countriesService.AddCountry(countryRequest1);
        CountryResponse countryResponse2 = await _countriesService.AddCountry(countryRequest2);
        */

        /*
        PersonAddRequest personRequest1 = _fixture.Build<PersonAddRequest>()
            .With(temp => temp.Email, "someone1@example.com")
            .Create();

        PersonAddRequest personRequest2 = _fixture.Build<PersonAddRequest>()
            .With(temp => temp.Email, "someone2@example.com")
            .Create();

        PersonAddRequest personRequest3 = _fixture.Build<PersonAddRequest>()
            .With(temp => temp.Email, "someone3@example.com")
            .Create();

        List<PersonAddRequest> peopleRequests = new List<PersonAddRequest>()
        {
            personRequest1,
            personRequest2,
            personRequest3
        };
        */

        List<Person> persons = new List<Person>()
        {
            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone1@example.com")
                .With(temp => temp.Country, null as Country)
                .Create(),

            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone2@example.com")
                .With(temp => temp.Country, null as Country)
                .Create(),

            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone3@example.com")
                .With(temp => temp.Country, null as Country)
                .Create()
        };

        List<PersonResponse> person_response_list_expected = persons.Select(temp => temp.ToPersonResponse()).ToList();

        /*
        List<PersonResponse> responseList = new List<PersonResponse>();


        foreach (PersonAddRequest personRequest in peopleRequests)
        {
            PersonResponse fullPeopleResponse = await _personsService.AddPerson(personRequest);
            responseList.Add(fullPeopleResponse);
        }
        */

        //print person_response_list_from_add
        _testOutputHelper.WriteLine("Expected: ");
        foreach (PersonResponse person_response in person_response_list_expected)
        {
            _testOutputHelper.WriteLine(person_response.ToString());
        }

        _personsRepositoryMock.Setup(temp => temp.GetAllPersons())
            .ReturnsAsync(persons);
        //Act
        List<PersonResponse> searchList = await _personsGetterService.GetFilteredPersons(nameof(Person.PersonName), "");

        //print person_response_list_from_add
        _testOutputHelper.WriteLine("Expected: ");
        foreach (PersonResponse person_update in searchList)
        {
            _testOutputHelper.WriteLine(person_update.ToString());
        }

        //Assert
        /*
        foreach (PersonResponse added in responseList)
        {
            Assert.Contains(added, searchList);
        }
        */
        searchList.Should().BeEquivalentTo(person_response_list_expected);
    }

    //First we will add a few people, and then we will search based on person name with some search string. It should return the matching people
    [Fact]
    public async Task GetFilteredPersons_SearchByPersonName_ToBeSuccessful()
    {
        List<Person> persons = new List<Person>()
        {
            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone1@example.com")
                .With(temp => temp.PersonName, "Sasha")
                .With(temp => temp.Country, null as Country)
                .Create(),

            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone2@example.com")
                .With(temp => temp.PersonName, "Samantha")
                .With(temp => temp.Country, null as Country)
                .Create(),

            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone3@example.com")
                .With(temp => temp.PersonName, "George")
                .With(temp => temp.Country, null as Country)
                .Create()
        };

        List<PersonResponse> person_response_list_expected = persons.Take(2).Select(temp => temp.ToPersonResponse()).ToList();

        /*
        List<PersonResponse> responseList = new List<PersonResponse>();


        foreach (PersonAddRequest personRequest in peopleRequests)
        {
            PersonResponse fullPeopleResponse = await _personsService.AddPerson(personRequest);
            responseList.Add(fullPeopleResponse);
        }
        */

        //print person_response_list_from_add
        _testOutputHelper.WriteLine("Expected: ");
        foreach (PersonResponse person_response in person_response_list_expected)
        {
            _testOutputHelper.WriteLine(person_response.ToString());
        }

        _personsRepositoryMock.Setup(temp => temp.GetFilteredPersons(It.IsAny<Expression<Func<Person, bool>>>()))
            .ReturnsAsync((Expression<Func<Person, bool>> predicate) =>
                persons.Where(predicate.Compile()).ToList());
        //Act
        List<PersonResponse> searchList = await _personsGetterService.GetFilteredPersons(nameof(Person.PersonName), "sa");

        //print person_response_list_from_add
        _testOutputHelper.WriteLine("Expected: ");
        foreach (PersonResponse person_update in searchList)
        {
            _testOutputHelper.WriteLine(person_update.ToString());
        }

        //Assert
        /*
        foreach (PersonResponse added in responseList)
        {
            Assert.Contains(added, searchList);
        }
        */
        searchList.Should().BeEquivalentTo(person_response_list_expected);
    }

    #endregion

    #region GetSortedPeople

    //When we sort based on PersonName in DESC, it should return persons list in descending on PersonsName
    [Fact]
    public async Task GetSortedPeople_ToBeSuccessful()
    {
        List<Person> persons = new List<Person>()
        {
            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone1@example.com")
                .With(temp => temp.Country, null as Country)
                .Create(),

            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone2@example.com")
                .With(temp => temp.Country, null as Country)
                .Create(),

            _fixture.Build<Person>()
                .With(temp => temp.Email, "someone3@example.com")
                .With(temp => temp.Country, null as Country)
                .Create()
        };

        List<PersonResponse> person_response_list_expected = persons.Select(temp => temp.ToPersonResponse()).ToList();

        _personsRepositoryMock.Setup(temp => temp.GetAllPersons()).ReturnsAsync(persons);
        
        //print responseList 
        _testOutputHelper.WriteLine("Expected:");
        foreach (PersonResponse person_ResponseList in person_response_list_expected)
        {
            _testOutputHelper.WriteLine(person_ResponseList.ToString());
        }

        List<PersonResponse> allPeople = await _personsGetterService.GetAllPersons();
        
        //Act
        List<PersonResponse> sortList = await _personsSorterService.GetSortedPeople(allPeople,
            nameof(Person.PersonName), SortOrderOptions.DESC);

        //print updatedList
        _testOutputHelper.WriteLine("Actual:");
        foreach (PersonResponse sort_List in sortList)
        {
            _testOutputHelper.WriteLine(sort_List.ToString());
        }

        /*
        responseList = responseList.OrderByDescending(temp => temp.PersonName).ToList();

        //Assert
        for(int i = 0; i< responseList.Count; i++)
        {
            Assert.Equal(responseList, sortList);
        }
        */
        sortList.Should().BeInDescendingOrder(temp => temp.PersonName, StringComparer.OrdinalIgnoreCase);
    }

    #endregion

    #region UpdatePerson

    //When we supply null as PersonUpdateRequest, it should throw ArgumentNullException
    [Fact]
    public async Task UpdatePerson_NullPerson_ToBeArgumentNullException()
    {
        //Arrange
        PersonUpdateRequest? person_update_request = null;

        //Assert
        /*
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            //Act
            await _personsService.UpdatePerson(person_update_request);
        });*/

        Func<Task> action = async () => { await _personsUpdaterService.UpdatePerson(person_update_request); };

        await action.Should().ThrowAsync<ArgumentNullException>();
    }

    //When we supply invalid person id, it should throw ArgumentException
    [Fact]
    public async Task UpdatePerson_InvalidPersonID_ToBeArgumentException()
    {
        //Arrange
        PersonUpdateRequest? person_update_request = _fixture.Build<PersonUpdateRequest>()
            .With(temp => temp.Email, "someone@example.com")
            .Create();

        _personsRepositoryMock.Setup(temp => temp.GetPersonByPersonID(person_update_request.PersonID))
            .ReturnsAsync((Person?)null);

        //Assert
        /*
        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            //Act
            await _personsService.UpdatePerson(person_update_request);
        });
        */

        //Act
        Func<Task> action = async () => { await _personsUpdaterService.UpdatePerson(person_update_request); };

        //Assert
        await action.Should().ThrowAsync<InvalidPersonIDException>();
    }

    //When PersonName is null, it should throw ArgumentException
    [Fact]
    public async Task UpdatePerson_PersonNameIsNull_ToBeArgumentException()
    {
        //Arrange
        Person person = _fixture.Build<Person>()
            .With(temp => temp.PersonName, null as string)
            .With(temp => temp.Email, "someone@example.com")
            .With(temp => temp.Country, null as Country)
            .With(temp => temp.Gender, "Male")
            .Create();

        PersonResponse person_response_from_add = person.ToPersonResponse();

        PersonUpdateRequest person_update_request =
            person_response_from_add.ToPersonUpdateRequest();

        person_update_request.PersonName = null;

        //Act
        Func<Task> action = async () =>
        {
            //Assert
            await _personsUpdaterService.UpdatePerson(person_update_request);
        };
        await action.Should().ThrowAsync<ArgumentException>();
    }

    //First, add a new person and try to update the person name and email
    [Fact]
    public async Task UpdatePerson_PersonFullDetails_ToBeSuccessful()
    {
        Person person = _fixture.Build<Person>()
            .With(temp => temp.PersonName, "Nasos")
            .With(temp => temp.Email, "someone@example.com")
            .With(temp => temp.Gender, "Male")
            .With(temp => temp.Country, null as Country)
            .Create();

        PersonResponse person_response_expected = person.ToPersonResponse();

        PersonUpdateRequest updateRequest = person_response_expected.ToPersonUpdateRequest();
        _personsRepositoryMock.Setup(temp => temp.UpdatePerson(It.IsAny<Person>()))
            .ReturnsAsync(person);
        
        _personsRepositoryMock.Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid?>()))
            .ReturnsAsync(person);
        
        //Act
        PersonResponse updatedPerson = await _personsUpdaterService.UpdatePerson(updateRequest);

        //Assert
        //Assert.Equal(getByIdResponse, updatedPerson);

        updatedPerson.Should().BeEquivalentTo(person_response_expected);
    }

    #endregion

    #region DeletePerson

    //If you supply an invalid PersonID, it should return false
    [Fact]
    public async Task DeletePerson_InvalidPersonID()
    {
        Guid personID = Guid.NewGuid();
        _personsRepositoryMock.Setup(temp => temp.GetPersonByPersonID(personID))
            .ReturnsAsync((Person?)null);

        //Act
        bool isDeleted = await _personsDeleterService.DeletePerson(personID);

        //Assert
        //Assert.False(isDeleted);
        isDeleted.Should().BeFalse();
    }

    //If you supply a valid PersonID, it should return true
    [Fact]
    public async Task DeletePerson_ValidPersonID_ToBeSuccessful()
    {
        //Arrange
        Person person = _fixture.Build<Person>()
            .With(temp => temp.Email, "example@email.com")
            .With(temp => temp.PersonName, "Nasos")
            .With(temp => temp.Country, null as Country)
            .With(temp => temp.Gender, "Male")
            .Create();

        PersonResponse person_response_from_add = person.ToPersonResponse();

        _personsRepositoryMock.Setup(temp => temp.DeletePersonByPersonID(It.IsAny<Guid?>()))
            .ReturnsAsync(true);

        _personsRepositoryMock.Setup(temp => temp.GetPersonByPersonID(It.IsAny<Guid?>()))
            .ReturnsAsync(person);
        
        //Act
        bool isDeleted = await _personsDeleterService.DeletePerson(person_response_from_add.PersonID);

        //Assert
        //Assert.True(isDeleted);
        isDeleted.Should().BeTrue();
    }

    #endregion
}
