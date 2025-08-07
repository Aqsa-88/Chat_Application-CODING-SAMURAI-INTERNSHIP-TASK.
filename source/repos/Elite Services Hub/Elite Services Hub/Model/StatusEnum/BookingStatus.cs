namespace Elite_Services_Hub.Model
{
    public class BookingStatus
    {
        public int BookingStatusId { get; set; }
        public string Name { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
