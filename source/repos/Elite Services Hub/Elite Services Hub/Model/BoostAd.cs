using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class BoostAd
    {
        [Key]
        public Guid AdId { get; set; }

        public int DurationDays { get; set; }
        public DateTime PaymentDate { get; set; }
        [ForeignKey("ProviderId")]
        public string ProviderId { get; set; }
        public virtual ApplicationUser Provider { get; set; }
        [ForeignKey("ServiceId")]
        public Guid ServiceId { get; set; }
        public virtual Service Service { get; set; }


        [ForeignKey("BoostAdStatus")]
        public int BoostAdStatusId { get; set; }
        public virtual BoostAdStatus BoostAdStatus { get; set; }


        [ForeignKey("AdTypeId")]
        public int AdTypeId { get; set; }
        public virtual AdType AdType { get; set; }

        public ICollection<Payment> Payments { get; set; }
    }

}
