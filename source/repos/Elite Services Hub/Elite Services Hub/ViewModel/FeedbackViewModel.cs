namespace Elite_Services_Hub.ViewModel
{
    public class FeedbackViewModel
    {
       
            public Guid FeedbackId { get; set; }

            public string Rating { get; set; }

            public DateTime CreatedAt { get; set; }

            public string AdminResponse { get; set; }

            public int StatusId { get; set; }
            public string StatusName { get; set; }

            public string CustomerId { get; set; }
            public string CustomerName { get; set; }

            public string ProviderId { get; set; }
         
            public Guid BookingId { get; set; }
          
            public Guid ServiceId { get; set; }
          
        

    }
}
