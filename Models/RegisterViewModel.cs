using System.ComponentModel.DataAnnotations;

namespace IdentityCourseApp.Models
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be minimum 6 characters.")]
        public string Password { get; set; }

        [Required]
        [Display(Name = "Course")]
        public string Course { get; set; }

        [Required]
        public string Gender { get; set; }
    }
}
