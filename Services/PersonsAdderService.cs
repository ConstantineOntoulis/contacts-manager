using System.Globalization;
using System.Linq.Expressions;
using CsvHelper;
using CsvHelper.Configuration;
using Entities;
using Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using RepositoryContracts;
using Serilog;
using SerilogTimings;
using ServiceContracts;
using ServiceContracts.DTO.PersonDTO;
using ServiceContracts.Enums;
using Services.Helpers;

namespace Services;

public class PersonsAdderService : IPersonsAdderService
{
    //Private field
    private readonly IPersonsRepository _personsRepository;
    //private readonly ICountriesService _countriesService;
    private readonly ILogger<PersonsAdderService> _logger;
    private readonly IDiagnosticContext _diagnosticContext;

    //constructor
    public PersonsAdderService(IPersonsRepository personsRepository, ILogger<PersonsAdderService> logger, IDiagnosticContext diagnosticContext)
    {
        _personsRepository = personsRepository;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    public async Task<PersonResponse> AddPerson(PersonAddRequest? personAddRequest)
    {
        //check if PersonAddRequest is not null
        if (personAddRequest == null)
        {
            throw new ArgumentNullException(nameof(personAddRequest));
        }

        //Model Validations
        ValidationHelper.ModelValidation(personAddRequest);

        //convert personAddRequest into Person Type
        Person person = personAddRequest.ToPerson();

        //generate PersonID
        person.PersonID = Guid.NewGuid();

        //add person object to persons list
        await _personsRepository.AddPerson(person);

        //await _personsRepository.SaveChangesAsync();
        //_db.sp_AddPerson(person);

        //convert the Person Object into PersonResponse type
        return person.ToPersonResponse();
    }
}