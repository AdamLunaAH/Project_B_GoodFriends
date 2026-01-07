using Microsoft.AspNetCore.Identity;
using Models.Interfaces;

namespace Models.Authorization;

public class User : IdentityUser<Guid>

{
    public string FirstName { get; set; }
    public string LastName { get; set; }
}


