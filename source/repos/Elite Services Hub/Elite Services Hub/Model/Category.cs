using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class Category
    {
        [Key]
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
        [ForeignKey("UserId")]
        public string AdminId { get; set; }
        public virtual ApplicationUser Admin_Id { get; set; }

        public ICollection<Service> Services { get; set; }
    }

}
