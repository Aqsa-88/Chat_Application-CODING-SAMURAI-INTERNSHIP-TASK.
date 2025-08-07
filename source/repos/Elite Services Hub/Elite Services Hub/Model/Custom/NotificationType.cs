using System.ComponentModel.DataAnnotations;
using Xamarin.Forms;

namespace Elite_Services_Hub.Model
{
    public class NotificationType
    {
        [Key]
        public int NotificationtypeId { get; set; }
        public string Notification_Type { get; set; }
        public ICollection<Notification> Notifications { get; set; }
    }
}
