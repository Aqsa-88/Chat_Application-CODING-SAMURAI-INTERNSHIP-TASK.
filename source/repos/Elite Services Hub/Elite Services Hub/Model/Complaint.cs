using Elite_Services_Hub.Changes;
using Microsoft.PowerBI.Api.Models;
using Stripe;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class Complaint
    {
        [Key]
        public Guid ComplaintId { get; set; }
        public string Reason { get; set; }
        public string Image_Url { get; set; }
        public DateTime Created_At { get; set; }
        public string Admin_Response { get; set; }

        [ForeignKey("ComplaintStatusId")]
        public int ComplaintStatusId { get; set; }
        public virtual ComplaintStatus ComplaintStatus { get; set; }
        [ForeignKey("CustomerId")]
        public string CustomerId { get; set; }
        public virtual ApplicationUser Customer { get; set; }
        [ForeignKey("ProviderId")]
        public string ProviderId { get; set; }
        public virtual ApplicationUser Provider { get; set; }
        [ForeignKey("BookingId")]
        public Guid BookingId { get; set; }
        public virtual Booking Booking { get; set; }

    }
}
