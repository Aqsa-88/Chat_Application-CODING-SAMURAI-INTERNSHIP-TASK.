namespace Elite_Services_Hub.ViewModel
{
    public class BoostAdViewModel
    {
      
            public Guid AdId { get; set; }

            public int DurationDays { get; set; }
            public DateTime PaymentDate { get; set; }

            public string ProviderId { get; set; }
         

            public Guid ServiceId { get; set; }
         

            public int StatusId { get; set; }
         

            public int AdTypeId { get; set; }
          

            // Optional: Include payments only if needed
            // public List<PaymentViewModel> Payments { get; set; }
        

    }
}
