namespace Elite_Services_Hub.ViewModel
{
    public class BookingViewModel
    {
        
            public Guid BookingId { get; set; }
            public int TotalAmount { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime BookingDate { get; set; }
            public string CancelReason { get; set; }
            public string PaymentStatus { get; set; }

            public int BookingStatusId { get; set; }
           

            public string CustomerId { get; set; }
       

            public string ProviderId { get; set; }
          
            public Guid ServiceId { get; set; }
         
            // Optional collections, can be added if needed:
            // public List<PaymentViewModel> Payments { get; set; }
            // public List<FeedbackViewModel> Feedbacks { get; set; }
            // public List<ComplaintViewModel> Complaints { get; set; }
        

    }
}
