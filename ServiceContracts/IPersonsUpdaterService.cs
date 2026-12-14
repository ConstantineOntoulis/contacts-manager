using ServiceContracts.DTO.PersonDTO;
using ServiceContracts.Enums;

namespace ServiceContracts;

/// <summary>
/// Represents business logic for manipulating Person Entity
/// </summary>
public interface IPersonsUpdaterService
{    /// <summary>
     /// Updates the specified person details based on the given person ID
     /// </summary>
     /// <param name="personUpdateRequest">Person details to update, including person ID</param>
     /// <returns>Returns the person response object after update</returns>
    Task<PersonResponse> UpdatePerson(PersonUpdateRequest? personUpdateRequest);
}