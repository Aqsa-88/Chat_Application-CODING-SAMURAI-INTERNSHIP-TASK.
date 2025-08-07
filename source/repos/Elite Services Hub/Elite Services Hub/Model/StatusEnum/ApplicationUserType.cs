namespace Elite_Services_Hub.Model
{
    public class ApplicationUserType
    {
        public int ApplicationUserTypeId { get; set; }
        public string Type { get; set; }
        public virtual ICollection<ApplicationUser> ApplicationUsers { get; set; }
    }
}
