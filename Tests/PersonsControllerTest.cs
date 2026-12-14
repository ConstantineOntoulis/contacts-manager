using AutoFixture;
using Moq;
using ServiceContracts.DTO.CountryDTO;
using ServiceContracts.DTO.PersonDTO;
using Xunit;
using contacts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using contacts.Filters.ActionFilters;
using ServiceContracts.Enums;
using FluentAssertions;
using ServiceContracts;

namespace Tests;

public class PeopleControllerTest
{
    private readonly IPersonsGetterService _personGetterService;
    private readonly ICountriesService _countriesService;

    private readonly Mock<ICountriesService> _mockCountriesService;
    private readonly Mock<IPersonsGetterService> _mockPersonService;
    private readonly Mock<IPersonsAdderService> _mockPersonAdderService;
    private readonly Mock<IPersonsSorterService> _mockPersonSorterService;
    private readonly Mock<IPersonsUpdaterService> _mockPersonUpdaterService;
    private readonly Mock<IPersonsDeleterService> _mockPersonDeleterService;
    private readonly Mock<ILogger<HomeController>> _loggerMock;

    private readonly Fixture _fixture;

    public PeopleControllerTest()
    {
        _fixture = new Fixture();
        _mockCountriesService = new Mock<ICountriesService>();
        _mockPersonService = new Mock<IPersonsGetterService>();
        _mockPersonAdderService = new Mock<IPersonsAdderService>();
        _mockPersonSorterService = new Mock<IPersonsSorterService>();
        _mockPersonUpdaterService = new Mock<IPersonsUpdaterService>();
        _mockPersonDeleterService = new Mock<IPersonsDeleterService>();
        _loggerMock = new Mock<ILogger<HomeController>>();
        _countriesService = _mockCountriesService.Object;
        _personGetterService = _mockPersonService.Object;
    }

    #region Index

    [Fact]
    public async Task Index_ShouldReturnIndexViewWithPeopleList()
    {
        //Arrange
        List<PersonResponse> responseList = _fixture.Create<List<PersonResponse>>();

        HomeController personDetailsController =
            new HomeController(_personGetterService, _mockPersonAdderService.Object,
                _mockPersonSorterService.Object, _mockPersonUpdaterService.Object,
                _mockPersonDeleterService.Object, _countriesService, _loggerMock.Object);

        _mockPersonService
            .Setup(temp => temp.GetFilteredPersons(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(responseList);

        _mockPersonSorterService
            .Setup(temp => temp.GetSortedPeople(It.IsAny<List<PersonResponse>>(), It.IsAny<string>(),
                It.IsAny<SortOrderOptions>()))
            .ReturnsAsync(responseList);

        //Act
        //create dummy figures as parameters for the action method arguments
        IActionResult result = await personDetailsController.Index(_fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<string>(),
            _fixture.Create<SortOrderOptions>());

        //Assert
        ViewResult viewResult = Assert.IsType<ViewResult>(result);

        viewResult.ViewData.Model.Should().BeAssignableTo<IEnumerable<PersonResponse>>();
        viewResult.ViewData.Model.Should().Be(responseList);
    }
    
    #endregion

    #region Create
    
    [Fact]
    public async Task Create_IfModelErrors_ToReturnCreateView()
    {
        //Arrange
        PersonAddRequest personRequest = _fixture.Create<PersonAddRequest>();
        PersonResponse personResponse = _fixture.Create<PersonResponse>();
        List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();

        HomeController personDetailsController =
            new HomeController(_personGetterService, _mockPersonAdderService.Object,
                _mockPersonSorterService.Object, _mockPersonUpdaterService.Object,
                _mockPersonDeleterService.Object, _countriesService, _loggerMock.Object);

        _mockCountriesService
            .Setup(temp => temp.GetAllCountries())
            .ReturnsAsync(countries);

        _mockPersonAdderService
            .Setup(temp => temp.AddPerson(It.IsAny<PersonAddRequest>()))
            .ReturnsAsync(personResponse);
        
        //Act
        //create fake model errors
        personDetailsController.ModelState.AddModelError(
            "PersonName", "Person Name cannot be empty");

        //personRequest needs to be supplied as an argument to this method
        IActionResult result = await ExecuteCreateFilterAsync(personDetailsController, personRequest);
        
        //Assert
        ViewResult viewResult = Assert.IsType<ViewResult>(result);

        viewResult.ViewData.Model.Should().BeOfType<PersonAddRequest>();
        viewResult.ViewData.Model.Should().Be(personRequest);
    }
    
    [Fact]
    public async Task Create_IfNoModelErrors_ToReturnToIndexView()
    {
        //Arrange
        PersonAddRequest personRequest = _fixture.Create<PersonAddRequest>();
        PersonResponse personResponse = _fixture.Create<PersonResponse>();
        List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();

        HomeController personDetailsController =
            new HomeController(_personGetterService, _mockPersonAdderService.Object,
                _mockPersonSorterService.Object, _mockPersonUpdaterService.Object,
                _mockPersonDeleterService.Object, _countriesService, _loggerMock.Object);

        _mockCountriesService
            .Setup(temp => temp.GetAllCountries())
            .ReturnsAsync(countries);

        _mockPersonAdderService
            .Setup(temp => temp.AddPerson(It.IsAny<PersonAddRequest>()))
            .ReturnsAsync(personResponse);

        HomeController personController = new HomeController(_personGetterService, _mockPersonAdderService.Object,
                _mockPersonSorterService.Object, _mockPersonUpdaterService.Object,
                _mockPersonDeleterService.Object, _countriesService, _loggerMock.Object);

        //Act
        //personRequest needs to be supplied as an argument to this method
        IActionResult result = await personDetailsController.Create(personRequest);
        
        //Assert
        RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(result);
        
        redirectResult.ActionName.Should().Be("Index");
    }
    
    #endregion
    
    [Fact]
    public async Task Create_IfModelStateIsInvalid_ShouldNotAddPerson()
    {
        // Arrange
        PersonAddRequest personRequest = _fixture.Create<PersonAddRequest>();

        List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();

        _mockCountriesService
            .Setup(temp => temp.GetAllCountries())
            .ReturnsAsync(countries);
        
        HomeController controller =
            new HomeController(_personGetterService, _mockPersonAdderService.Object,
                _mockPersonSorterService.Object, _mockPersonUpdaterService.Object,
                _mockPersonDeleterService.Object, _countriesService, _loggerMock.Object);

        controller.ModelState.AddModelError(
            "PersonName", "Person Name cannot be empty");

        // Act
        await ExecuteCreateFilterAsync(controller, personRequest);

        // Assert
        _mockPersonAdderService.Verify(
            temp => temp.AddPerson(It.IsAny<PersonAddRequest>()),
            Times.Never);
    }
    
    private async Task<IActionResult> ExecuteCreateFilterAsync(HomeController controller, PersonAddRequest personRequest)
    {
        var actionContext = new ActionContext(new DefaultHttpContext(), new RouteData(),
            new ControllerActionDescriptor(), controller.ModelState);

        controller.ControllerContext = new ControllerContext(actionContext);

        var filter = new PersonCreateAndEditPostActionFilter(_countriesService);
        var filters = new List<IFilterMetadata> { filter };
        var arguments = new Dictionary<string, object?> { ["personRequest"] = personRequest };
        var executingContext = new ActionExecutingContext(actionContext, filters, arguments, controller);
        IActionResult? actionResult = null;

        await filter.OnActionExecutionAsync(executingContext, async () =>
        {
            actionResult = await controller.Create(personRequest);
            return new ActionExecutedContext(actionContext, filters, controller) { Result = actionResult };
        });

        return executingContext.Result ?? actionResult
            ?? throw new InvalidOperationException("Neither the filter nor the action returned a result.");
    }
}