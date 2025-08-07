using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.ViewModel
{
    public class Responses
    {
        [Key]
        public string? Status { get; set; }
        public string? Message { get; set; }
        [NotMapped]
        public object data { get; set; }
    }
}
