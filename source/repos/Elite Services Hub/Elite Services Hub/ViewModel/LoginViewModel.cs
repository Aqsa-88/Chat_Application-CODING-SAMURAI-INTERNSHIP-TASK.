using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

    }
    public class ExternalAuthDto
    {
        public string Provider { get; set; }
        public string IdToken { get; set; }
    }
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public bool IsAuthSuccessful { get; set; }
    }
}
