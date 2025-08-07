using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.Model
{
    public class Methodtype
    {
        [Key]
        public int MethodTypeId { get; set; }
        public string Method_Type { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
