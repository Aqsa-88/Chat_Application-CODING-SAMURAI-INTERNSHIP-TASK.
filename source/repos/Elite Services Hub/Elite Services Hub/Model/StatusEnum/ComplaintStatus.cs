namespace Elite_Services_Hub.Model
{
    public class ComplaintStatus
    {
        public int ComplaintStatusId { get; set; }
        public string Name { get; set; }
        public ICollection<Complaint> Complaints { get; set; }
    }
}
