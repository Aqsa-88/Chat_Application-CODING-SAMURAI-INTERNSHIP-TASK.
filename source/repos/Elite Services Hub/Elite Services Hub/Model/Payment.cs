using Elite_Services_Hub.Changes;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class Payment
    {
            public Guid PaymentId { get; set; }
        public string Amount { get; set; }
        public string PaymentDate { get; set; }

        [ForeignKey("PaymentStatusId")]
        public int PaymentStatusId { get; set; }
        public virtual PaymentStatus PaymentStatus { get; set; }


        [ForeignKey("MethodTypeId")]
        public int MethodTypeId { get; set; }
        public virtual Methodtype MethodType { get; set; }
        [ForeignKey("BookingId")]
        public Guid BookingId { get; set; }
        public virtual Booking Booking { get; set; }
        [ForeignKey("AdTypeId")]
        public int AdTypeId { get; set; }
        public virtual AdType Adtype { get; set; }
    }
}
