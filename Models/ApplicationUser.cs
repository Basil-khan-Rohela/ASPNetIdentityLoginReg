using Microsoft.AspNetCore.Identity;

namespace IdentityCourseApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Course { get; set; }
        public string Gender { get; set; }
    }
}
