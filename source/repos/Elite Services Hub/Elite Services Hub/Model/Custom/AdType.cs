using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.Model
{
    public class AdType
    {
        [Key]
        public int AdTypeId { get; set; }
        public string Ad_Type { get; set; }

        public ICollection<BoostAd> BoostAd { get; set; }
        public ICollection<Payment> Payments { get; set; }

    }
}
