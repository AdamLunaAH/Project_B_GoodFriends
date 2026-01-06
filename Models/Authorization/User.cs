using Microsoft.AspNetCore.Identity;
using Models.Interfaces;

namespace Models.Authorization;

public class User : IdentityUser<Guid>, IUser
// ,IUser
{
    // public Guid UserId { get; set; }

    public string FirstName { get; set; }
    public string LastName { get; set; }
    // public string UserName { get; set; }
    // public string Email { get; set; }
    // public string Password { get; set; }

    // public string UserRole { get; set; }
}


