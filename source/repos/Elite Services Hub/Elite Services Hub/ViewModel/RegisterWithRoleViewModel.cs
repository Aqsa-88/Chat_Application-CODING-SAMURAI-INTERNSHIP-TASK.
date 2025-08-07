using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.ViewModel
{
    public class RegisterWithRoleViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required, EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Please select a valid role")]
        [Range(2, 3, ErrorMessage = "Select either 2 (ServiceProvider) or 3 (Customer)")]
        public int ApplicationUserTypeId { get; set; }  // 2 = ServiceProvider, 3 = Customer
    }
}
