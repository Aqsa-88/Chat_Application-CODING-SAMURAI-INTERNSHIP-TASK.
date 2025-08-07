using Elite_Services_Hub.Model.Custom;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class Service
    {
        public Guid ServiceId { get; set; } // PK
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Location { get; set; }
        public string ApprovalReason { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string AvailableDays { get; set; }
        [NotMapped]
        public string ImagePath { get; set; }

        public string AccountNo { get; set; }
        public Guid? ApprovedBy { get; set; }
        [ForeignKey("CategoryId")]
        public Guid CategoryId { get; set; }
        public virtual Category Category { get; set; }
        [ForeignKey("ProviderId")]
        public string ProviderId { get; set; }
        public virtual ApplicationUser Provider { get; set; }
       // [ForeignKey("UnitId")]
        public int UnitId { get; set; }
        public virtual PricingUnit PricingUnit { get; set; }
       
        [ForeignKey("ServiceStatusId")]
        public int ServiceStatusId { get; set; }
        public virtual ServiceStatus Servicestatus { get; set; }

        public ICollection<BoostAd> BoostAds { get; set; }
        public ICollection<Feedback> Feedbacks { get; set; }
        public ICollection<Booking> Bookings { get; set; }
    }

}
/*
  [ForeignKey("StatusId")]
        public int StatusId { get; set; }
        public virtual Status Status { get; set; }
 */
