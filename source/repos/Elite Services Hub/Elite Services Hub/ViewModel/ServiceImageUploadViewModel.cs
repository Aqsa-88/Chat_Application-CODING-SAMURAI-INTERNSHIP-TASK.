using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.ViewModel
{
    public class ServiceImageUploadViewModel
    {
        public Guid ServiceId { get; set; }
        public IFormFile ImageFile { get; set; }

    }
}
