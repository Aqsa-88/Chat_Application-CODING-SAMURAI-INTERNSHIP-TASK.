using Microsoft.AspNetCore.Identity;
using Microsoft.PowerBI.Api.Models;
using Stripe;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class ApplicationUser : IdentityUser
    {
   
        public string Name  { get; set; }
         public string Email { get; set; }
       // public string Password { get; set; }
        public string Phone { get; set; }
        public string LastActive { get; set; }
        public DateTime JoinedDate { get; set; }
        [NotMapped]
        public IFormFile ProfilePicture { get; set; }

       /* [ForeignKey("RoleId")]
        public int RoleId { get; set; }
        public virtual Role Role { get; set; }*/
      
        [ForeignKey("ApplicationUserTypeId")]
        public int ApplicationUserTypeId { get; set; }
        public virtual ApplicationUserType ApplicationUserType { get; set; }

        [ForeignKey("ApplicationUserStatusId")]
        public int ApplicationUserStatusId { get; set; }
        public virtual ApplicationUserStatus ApplicationUserStatus { get; set; }
        public ICollection<Service> Services { get; set; }
        public ICollection<Category> Catagories { get; set; }
   
        public ICollection<BoostAd> BoostAd { get; set; }
        public ICollection<Feedback> Feedbacks { get; set; }
        public ICollection<Complaint> Complaints { get; set; }
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Notification> Notifications { get; set; }
        // public ICollection<Enrollment> enrollments { get; set; }
    }
}
