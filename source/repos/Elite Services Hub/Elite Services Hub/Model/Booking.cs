using Elite_Services_Hub.Changes;
using Microsoft.PowerBI.Api.Models;
using Stripe;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class Booking
    {
        [Key]
        public Guid BookingId { get; set; }
        public int TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime BookingDate { get; set; }
        public string CancelReason { get; set; }
        public string PaymentStatus { get; set; }

        [ForeignKey("BookingStatusId")]
        public int BookingStatusId { get; set; }
        public virtual BookingStatus BookingStatus { get; set; }
        [ForeignKey("CustomerId")]
        public string CustomerId { get; set; }
        public virtual ApplicationUser Customer { get; set; }
        [ForeignKey("ProviderId")]
        public string ProviderId { get; set; }
        public virtual ApplicationUser Provider { get; set; }
        [ForeignKey("ServiceId")]
        public Guid ServiceId { get; set; }
        public virtual Service Service { get; set; }

        public ICollection<Payment> Payments { get; set; }
        public ICollection<Feedback> Feedbacks { get; set; }
        public ICollection<Complaint> Complaints { get; set; }
    }


}
