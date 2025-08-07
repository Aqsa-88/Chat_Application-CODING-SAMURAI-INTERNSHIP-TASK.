using System.ComponentModel.DataAnnotations;

namespace Elite_Services_Hub.Model
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        public string Role_Type { get; set; }
     //   public ICollection<ApplicationUser> Applictionuser { get; set; }
    }
}
