using Elite_Services_Hub.Changes;
using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.ViewModel
{
    public class RegisterViewModel
    {
        public string Username { get; set; }
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
        [Required(ErrorMessage = "PhoneNumber is required")]
        [Display(Name = "PhoneNumber")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "UserType is required (e.g., Customer or Provider)")]
        public ApplicationUserTypeEnum UserType { get; set; } // Enum: Customer = 1, Provider = 2
    }
}
