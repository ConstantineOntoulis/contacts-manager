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

public class PersonsGetterService : IPersonsGetterService
{
    //Private field
    private readonly IPersonsRepository _personsRepository;
    //private readonly ICountriesService _countriesService;
    private readonly ILogger<PersonsGetterService> _logger;
    private readonly IDiagnosticContext _diagnosticContext;

    //constructor
    public PersonsGetterService(IPersonsRepository personsRepository, ILogger<PersonsGetterService> logger, IDiagnosticContext diagnosticContext)
    {
        _personsRepository = personsRepository;
        _logger = logger;
        _diagnosticContext = diagnosticContext;
    }

    public virtual async Task<List<PersonResponse>> GetAllPersons()
    {
        _logger.LogInformation("GetAllPersons of PersonsService");
        
        var persons = await _personsRepository.GetAllPersons();

        //SELECT * from Persons
        return persons
            .Select(temp => temp.ToPersonResponse()).ToList();

        /*
        return _db.sp_GetAllPersons()
            .Select(temp => ConvertPersonToPersonResponse(temp)).ToList();
        */
        //Need to do the same or UPDATE and DELETE Person!!
    }

    public virtual async Task<PersonResponse?> GetPersonByPersonID(Guid? personID)
    {
        if (personID == null)
            return null;

        Person? person = await _personsRepository.GetPersonByPersonID(personID);

        if (person == null)
            return null;

        return person.ToPersonResponse();
    }

    public virtual async Task<List<PersonResponse>> GetFilteredPersons(
        string searchBy, string? searchString)
    {
        _logger.LogInformation("GetFilteredPersons of PersonsService");
        
        // Return all people if no search criteria are provided
        if (string.IsNullOrWhiteSpace(searchBy) ||
            string.IsNullOrWhiteSpace(searchString))
        {
            List<PersonResponse> people;

            using (Operation.Time("Time for Filtered Persons from Database"))
            {
                people = await GetAllPersons();
            }
            
            _diagnosticContext.Set("People", people);

            return people;
        }

        // Handle date filtering separately
        if (searchBy == nameof(PersonResponse.DateOfBirth))
        {
            List<PersonResponse> allPeople;

            using (Operation.Time("Retrieval Timing: GetPeopleList (DateOfBirth)"))
            {
                allPeople = await GetAllPersons();
            }    
            
            return allPeople.Where(person =>
                    person.DateOfBirth?.ToString("dd MMM yyyy")
                        .Contains(searchString, StringComparison.OrdinalIgnoreCase) == true)
                .ToList();
        }

        // Prepare the search term
        string searchTerm = searchString.ToLowerInvariant();

        // Define the filtering condition
        Expression<Func<Person, bool>>? predicate = searchBy switch
        {
            nameof(PersonResponse.PersonName) =>
                person => person.PersonName != null &&
                          person.PersonName.ToLower().Contains(searchTerm),

            nameof(PersonResponse.Email) =>
                person => person.Email != null &&
                          person.Email.ToLower().Contains(searchTerm),

            nameof(PersonResponse.Gender) =>
                person => person.Gender != null &&
                          person.Gender.ToLower().Contains(searchTerm),

            nameof(PersonResponse.CountryID) =>
                person => person.Country != null &&
                          person.Country.CountryName != null &&
                          person.Country.CountryName.ToLower().Contains(searchTerm),

            nameof(PersonResponse.Address) =>
                person => person.Address != null &&
                          person.Address.ToLower().Contains(searchTerm),

            _ => null
        };
        
        // Default case: Return all people if searchBy is invalid
        if (predicate is null)
        {
            List<PersonResponse> allPeople;

            using (Operation.Time("Retrieval Timing: GetAllPersons (Default)"))
            {
                allPeople = await GetAllPersons();
            }

            return allPeople;
        }

        if (predicate == null)
            return await GetAllPersons();

        // Retrieve filtered people from the repository
        List<Person> matchingPeople;

        using (Operation.Time("Time for Filtered Persons from Database"))
        {
            matchingPeople = await _personsRepository.GetFilteredPersons(predicate);
        }

        _diagnosticContext.Set("Persons", matchingPeople);
        
        // Convert Person entities into PersonResponse objects
        return matchingPeople
            .Select(person => person.ToPersonResponse())
            .ToList();
    }

    public virtual async Task<MemoryStream> GetPersonsCSV()
    {
        MemoryStream memoryStream = new MemoryStream();
        StreamWriter streamWriter = new StreamWriter(memoryStream);

        CsvConfiguration csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture);

        CsvWriter csvWriter = new CsvWriter(streamWriter, csvConfiguration);

        //Writes all property names as headings. Eg: Id, Name
        //csvWriter.WriteHeader<PersonResponse>(); //PersonID, PersonName...

        //PersonName, Email, DateOfBirth, Age, Gender, Country, Address, ReceiveNewsLetters
        csvWriter.WriteField(nameof(PersonResponse.PersonName));
        csvWriter.WriteField(nameof(PersonResponse.Email));
        csvWriter.WriteField(nameof(PersonResponse.DateOfBirth));
        csvWriter.WriteField(nameof(PersonResponse.Age));
        csvWriter.WriteField(nameof(PersonResponse.Gender));
        csvWriter.WriteField(nameof(PersonResponse.Country));
        csvWriter.WriteField(nameof(PersonResponse.Address));
        csvWriter.WriteField(nameof(PersonResponse.ReceiveNewsLetters));

        csvWriter.NextRecord();

        List<PersonResponse> persons = await GetAllPersons();

        foreach (PersonResponse person in persons)
        {
            csvWriter.WriteField(person.PersonName);
            csvWriter.WriteField(person.Email);
            if (person.DateOfBirth.HasValue)
                csvWriter.WriteField(person.DateOfBirth.Value.ToString("dd-MM-yyyy"));
            else
                csvWriter.WriteField("");

            csvWriter.WriteField(nameof(person.Age));
            csvWriter.WriteField(nameof(person.Gender));
            csvWriter.WriteField(nameof(person.Country));
            csvWriter.WriteField(nameof(person.Address));
            csvWriter.WriteField(nameof(person.ReceiveNewsLetters));

            csvWriter.NextRecord();
            csvWriter.Flush();
        }

        //Writes all objects in the given collection Eg: Id, Name
        //                                               1, abc
        //                                               2, def
        //await csvWriter.WriteRecordsAsync(persons);
        //1,abc,...

        memoryStream.Position = 0;
        return memoryStream;
    }

    public virtual async Task<MemoryStream> GetPersonsExcel()
    {
        MemoryStream memoryStream = new MemoryStream();
        using (ExcelPackage excelPackage = new ExcelPackage())
        {
            ExcelWorksheet workSheet = excelPackage.Workbook.Worksheets.Add("PersonsSheet");

            workSheet.Cells["A1"].Value = "Person Name";
            workSheet.Cells["B1"].Value = "Email";
            workSheet.Cells["C1"].Value = "Date of Birth";
            workSheet.Cells["D1"].Value = "Age";
            workSheet.Cells["E1"].Value = "Gender";
            workSheet.Cells["F1"].Value = "Country";
            workSheet.Cells["G1"].Value = "Address";
            workSheet.Cells["H1"].Value = "Receive News Letters";

            using (ExcelRange headerCells = workSheet.Cells["A1:H1"])
            {
                headerCells.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                headerCells.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                headerCells.Style.Font.Bold = true;
            }

            int row = 2;

            List<PersonResponse> persons = await GetAllPersons();       

            foreach (PersonResponse person in persons)
            {
                workSheet.Cells[row, 1].Value = person.PersonName;
                workSheet.Cells[row, 2].Value = person.Email;
                if (person.DateOfBirth.HasValue)
                    workSheet.Cells[row, 3].Value = person.DateOfBirth.Value.ToString("dd-MM-yyyy");
                workSheet.Cells[row, 4].Value = person.Age;
                workSheet.Cells[row, 5].Value = person.Gender;
                workSheet.Cells[row, 6].Value = person.Country;
                workSheet.Cells[row, 7].Value = person.Address;
                workSheet.Cells[row, 8].Value = person.ReceiveNewsLetters;

                row++;
            }

            workSheet.Cells[$"A1:H{row}"].AutoFitColumns();

            await excelPackage.SaveAsAsync(memoryStream);
        }

        memoryStream.Position = 0;
        return memoryStream;
    }
}