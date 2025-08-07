namespace Elite_Services_Hub.ViewModel
{
    public class NotificationViewModel
    {
        
            public Guid NotificationId { get; set; }

            public string Title { get; set; }

            public string Message { get; set; }

            public decimal Amount { get; set; }

            public bool IsRead { get; set; }

            public DateTime CreatedAt { get; set; }

            public string UserId { get; set; }
        
            public int NotificationTypeId { get; set; }
         
            // Optional: You can return a base64 string or image URL if needed
            public string ImageUrl { get; set; }
        

    }
}
