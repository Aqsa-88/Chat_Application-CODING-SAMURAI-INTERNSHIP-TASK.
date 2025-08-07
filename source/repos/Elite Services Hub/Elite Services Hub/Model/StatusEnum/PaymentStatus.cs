namespace Elite_Services_Hub.Model
{
    public class PaymentStatus
    {

        public int PaymentStatusId { get; set; }
        public string Name { get; set; }
        public ICollection<Payment> Payments { get; set; }
    }
}
