namespace Elite_Services_Hub.ViewModel
{
    public class MessageViewModel
    {
      
            public Guid MessageId { get; set; }

            public string Content { get; set; }

            public int Rating { get; set; }

            public string MediaUrl { get; set; }

            public string MediaType { get; set; }

            public string IsRead { get; set; }

            public DateTime TimeStamp { get; set; }

            public string SenderId { get; set; }
          

            public string ReceiverId { get; set; }
           

            public Guid BookingId { get; set; }
           
      
    }
}
