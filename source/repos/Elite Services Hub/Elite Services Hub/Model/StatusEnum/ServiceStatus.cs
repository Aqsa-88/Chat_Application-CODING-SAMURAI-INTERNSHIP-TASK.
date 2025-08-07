namespace Elite_Services_Hub.Model
{
    public class ServiceStatus
    {
        public int ServiceStatusId { get; set; }
        public string Name { get; set; }
        public ICollection<Service> Services { get; set; }
    }
}
