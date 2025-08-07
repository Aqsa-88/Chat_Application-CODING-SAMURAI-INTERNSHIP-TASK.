using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.Model.Custom
{
    public class PricingUnit
    {
        [Key]
        public int UnitId { get; set; }
        public string Unit_Type { get; set; }

       public ICollection<Service> Services { get; set; }

    }
}
