using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.ViewModel
{
    public class ApplicationuserViewModel
    {

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required, MinLength(11), MaxLength(11)]
        public string Password { get; set; }

       // [Required, EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        public string Phone { get; set; }

        public string LastActive { get; set; }

        public IFormFile ProfilePicture { get; set; }

        
        public int ApplicationUserTypeId { get; set; }



        //  [Required(ErrorMessage = "Status is required")]
        public int ApplicationUserStatusId { get; set; }


    }
}
