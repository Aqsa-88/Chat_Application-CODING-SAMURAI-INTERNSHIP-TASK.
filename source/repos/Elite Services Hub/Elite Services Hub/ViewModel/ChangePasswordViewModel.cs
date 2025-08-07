using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.ViewModel
{
    public class ChangePasswordViewModel
    {
        public class EmailDto
        {
            public string Email { get; set; }
        }

        public class ResetPasswordDto
        {
            public string Email { get; set; }
            public string Token { get; set; }
            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "New password")]
            public string NewPassword { get; set; }
            [DataType(DataType.Password)]
            [Display(Name = "Confirm new password")]
            [Compare("NewPassword", ErrorMessage =
           "The new password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; }
        }

    }
}
