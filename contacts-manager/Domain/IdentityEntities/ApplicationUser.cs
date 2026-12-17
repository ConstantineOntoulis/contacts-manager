using Microsoft.AspNetCore.Identity;

namespace contacts.Domain.IdentityEntities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string? PersonName  { get; set; }
    
}