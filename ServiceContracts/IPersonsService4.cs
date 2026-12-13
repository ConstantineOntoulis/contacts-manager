using ServiceContracts.DTO.PersonDTO;
using ServiceContracts.Enums;

namespace ServiceContracts;

/// <summary>
/// Represents business logic for manipulating Person Entity
/// </summary>
public interface IPersonsService4
{
    /// <summary>
    /// Adds a new person into the list of persons
    /// </summary>
    /// <param name="personAddRequest">Person to add</param>
    /// <returns>Returns the same person details,along with newly generated PersonID</returns>
    Task<PersonResponse> AddPerson(PersonAddRequest personAddRequest);

    /// <summary>
    /// Returns all people
    /// </summary>
    /// <returns>Returns a list of objects of PersonResponse type</returns>
    Task<List<PersonResponse>> GetAllPersons();

    /// <summary>
    /// Returns the person object based on the given person id
    /// </summary>
    /// <param name="personID">Person id to search</param>
    /// <returns>Returns atching person object</returns>
    Task<PersonResponse?> GetPersonByPersonID(Guid? personID);

    /// <summary>
    /// Returns all person objects that matches with the given search field and search string
    /// </summary>
    /// <param name="searchBy">Search field to search</param>
    /// <param name="searchString">Search string to search</param>
    /// <returns>Returns all matching persons based on the given search field and search string</returns>
    Task<List<PersonResponse>> GetFilteredPersons(string searchBy, string? searchString);

    /// <summary>
    /// Returns sorted list of people
    /// </summary>
    /// <param name="allPeople">Represents list of people to sort</param>
    /// <param name="sortBy">Name of the property (key), based on which the people should be sorted</param>
    /// <param name="sortOrder">ASC or DESC</param>
    /// <returns>Returns sorted people as PersonResponse list</returns>
    Task<List<PersonResponse>> GetSortedPeople(List<PersonResponse> allPeople, string sortBy, SortOrderOptions sortOrder);
    
    Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest);

    /// <summary>
    /// Deletes a person based on the given person id
    /// </summary>
    /// <param name="personID">PersonID to delete</param>
    /// <returns>Returns true, if the deletion is successful; otherwise false</returns>
    Task<bool> DeletePerson(Guid? personID);

    /// <summary>
    /// Returns persons as CSV
    /// </summary>
    /// <returns>Returns the memory stream with CSV data of persons</returns>
    Task<MemoryStream> GetPersonsCSV();

    /// <summary>
    /// Returns persons as Excel
    /// </summary>
    /// <returns>Returns the memory stream with Excel data of persons</returns>
    Task<MemoryStream> GetPersonsExcel();
}