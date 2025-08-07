namespace Elite_Services_Hub.ViewModel
{
    public class ComplaintViewModel
    {
        
            public Guid ComplaintId { get; set; }
            public string Reason { get; set; }
            public string ImageUrl { get; set; }
            public DateTime CreatedAt { get; set; }
            public string AdminResponse { get; set; }

            public int StatusId { get; set; }
         
            public string CustomerId { get; set; }
           

            public string ProviderId { get; set; }
         
            public Guid BookingId { get; set; }
          
      

    }
}
