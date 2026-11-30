using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceContracts;
using ServiceContracts.DTO.CountryDTO;
using ServiceContracts.DTO.PersonDTO;

namespace contacts.Filters.ActionFilters;

public class PersonCreateAndEditPostActionFilter : IAsyncActionFilter
{
    private readonly ICountriesService _countriesService;

    public PersonCreateAndEditPostActionFilter(ICountriesService countriesService)
    {
        _countriesService = countriesService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.Controller is not HomeController homeController || homeController.ModelState.IsValid)
        {
            await next();
            return;
        }

        List<CountryResponse> countries = await _countriesService.GetAllCountries();

        homeController.ViewBag.Countries = countries
            .Select(temp => new SelectListItem()
            {
                Text = temp.CountryName,
                Value = temp.CountryID
                    .ToString()
            }).ToList();

        homeController.ViewBag.Errors = homeController.ModelState.Values
            .SelectMany(x => x.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        //Retrieve the personRequest argument from the action method
        if (!context.ActionArguments.TryGetValue("personRequest", out var personRequest))
        {
            throw new InvalidOperationException("The required personRequest argument was not found.");
        }

        //Determine which view to return based on the submitted DTO type
        string viewName = personRequest switch
        {
            PersonAddRequest => "CreatePerson",
            PersonUpdateRequest => "EditPerson",
            _ => throw new InvalidOperationException("Unsupported request type.")
        };

        //Instead of returning a ViewResult directly,
        //we short-circuit the pipeline by assigning the result to context.Result

        context.Result = homeController.View(viewName, personRequest);

        //Short-circuits or skips the subsequent action filters & action method
    }
}