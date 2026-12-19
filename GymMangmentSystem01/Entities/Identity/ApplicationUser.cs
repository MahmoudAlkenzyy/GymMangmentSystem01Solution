using Microsoft.AspNetCore.Identity;

namespace GymMangmentSystem01.Entities.Identity
{
    public class ApplicationUser:IdentityUser
    {
        public string FirsrName { get; set; } = default!;
        public string LastName { get; set; } = default!;

    }
}
