namespace Elite_Services_Hub.Model
{
    public class ApplicationUserStatus
    {
        public int ApplicationUserStatusId { get; set; }
        public string Name { get; set; }
        public ICollection<ApplicationUser> ApplicationUsers { get; set; }
    }
}
