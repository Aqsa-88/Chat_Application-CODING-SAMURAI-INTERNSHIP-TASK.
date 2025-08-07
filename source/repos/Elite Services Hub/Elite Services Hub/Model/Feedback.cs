using Elite_Services_Hub.Changes;
using Microsoft.PowerBI.Api.Models;
using Stripe;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class Feedback
    {
        [Key]
        public Guid FeedbackId { get; set; }
        public String Rating { get; set; }
        [NotMapped]
        public IFormFile ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        public string AdminResponse { get; set; }
        [ForeignKey("FeedbackStatusId")]
        public int FeedbackStatusId { get; set; }
        public virtual FeedbackStatus FeedbackStatus { get; set; }

        [ForeignKey("CustomerId")]
        public string CustomerId { get; set; }
        public virtual ApplicationUser Customer { get; set; }
        [ForeignKey("ProviderId")]
        public string ProviderId { get; set; }
        public virtual ApplicationUser Provider { get; set; }
        [ForeignKey("BookingId")]
        public Guid BookingId { get; set; }
        public virtual Booking Booking { get; set; }
        [ForeignKey("ServiceId")]
        public Guid ServiceId { get; set; }
        public virtual Service Service { get; set; }
    }

}
