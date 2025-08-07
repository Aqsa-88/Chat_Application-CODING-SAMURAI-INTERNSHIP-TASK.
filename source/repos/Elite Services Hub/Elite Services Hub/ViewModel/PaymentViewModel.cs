using Elite_Services_Hub.Model;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.ViewModel
{
    public class PaymentViewModel
    {
      
            public Guid PaymentId { get; set; }

            public string Amount { get; set; }

            public string PaymentDate { get; set; }

            public int StatusId { get; set; }
            public string StatusName { get; set; }

            public int MethodTypeId { get; set; }
          

            public Guid BookingId { get; set; }
          

            public int AdTypeId { get; set; }
            
       

    }
}
