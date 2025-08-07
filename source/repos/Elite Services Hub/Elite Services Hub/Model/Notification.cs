using Microsoft.PowerBI.Api.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class Notification
    {
        [Key]
        public Guid NotificationId { get; set; }
        public string Message { get; set; }
        public string Title { get; set; }
        [NotMapped]
        public IFormFile Image { get; set; }
        public decimal Amount { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        [ForeignKey("UserId")]
        public string UserId { get; set; }
        public virtual ApplicationUser ApplicationUser { get; set; }
        [ForeignKey("NotificationTypeId")]
        public int NotificationTypeId { get; set; }
        public virtual NotificationType NotificationType { get; set; }
    }

}
