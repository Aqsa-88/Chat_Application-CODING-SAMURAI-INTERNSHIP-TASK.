using Microsoft.PowerBI.Api.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class Message
    {
        [Key]
        public Guid MessageId { get; set; }
        public string Content { get; set; }
        public int Rating { get; set; }
        public string MediaUrl { get; set; }
        public string MediaType { get; set; }
        public string IsRead { get; set; }
        public DateTime TimeStamp { get; set; }

        [ForeignKey("SenderId")]
        public string SenderId { get; set; }
        public virtual ApplicationUser Sender { get; set; }

        [ForeignKey("ReceiverId")]
        public string ReceiverId { get; set; }
        public virtual ApplicationUser Reciver { get; set; }

        [ForeignKey("BookingId")]
        public Guid BookingId { get; set; }
        public virtual Booking Booking { get; set; }
    }
}