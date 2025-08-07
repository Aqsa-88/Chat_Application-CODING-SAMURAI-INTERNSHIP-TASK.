using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.ViewModel
{
    public class ServicesViewModel
    {
        public Guid ServiceId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }

        public string Location { get; set; }

        public string ApprovalReason { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string AvailableDays { get; set; }

     //   public IFormFile? ImagePath { get; set; }  // ✅ just the filename/path here

        public string AccountNo { get; set; }

        public Guid? ApprovedBy { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public Guid CategoryId { get; set; }

      

        [Required(ErrorMessage = "Provider is required")]
        public string ProviderId { get; set; }

       

        [Required(ErrorMessage = "Unit is required")]
        public int UnitId { get; set; }

      

        [Required(ErrorMessage = "Status is required")]
        public int StatusId { get; set; }

        
    }
}
