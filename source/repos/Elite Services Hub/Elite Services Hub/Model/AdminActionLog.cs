using Microsoft.PowerBI.Api.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Xamarin.Forms;

namespace Elite_Services_Hub.Model
{
    public class AdminActionLog
    {
        [Key]
        public Guid LogId { get; set; }
        public string Reason { get; set; }
        
        public string Action_Date { get; set; } // e.g., Create, Update, Delete
        public string Action_Type { get; set; }

        public string Target_Type { get; set; } // e.g., User, Service, Category
        [ForeignKey("target_id")]
        public string TargetId { get; set; }
         public virtual ApplicationUser TargetUser { get; set; }
       
        public DateTime timestamp { get; set; }
        [ForeignKey("target_id")]
        public string AdminId { get; set; }
        public virtual ApplicationUser Admin { get; set; }
        public virtual ApplicationUser ApplictionUser { get; set; }
    }
}
