namespace Elite_Services_Hub.Changes
{
    public enum ApplicationUserTypeEnum
    {
        Admin = 1,
        Customer = 2,
        ServiceProvider = 3
    }

    public enum ApplicationUserStatusEnum
    {
        Active = 1,
        Blocked = 2,
       InActive = 3
    }
    public enum MediaTypeEnum
    {
        Image =1,
        Video = 2,
        Audio = 3,
        Document = 4
    }
    public enum FeedbackStatus
    {
        Paid = 1,
        Unpaid = 2,
        Failed = 3
    }

    public enum ComplaintStatus
    {
        Pending = 1,
        UnderReview = 2,
        Resolved = 3,
        Cancelled = 4
    }

    public enum UserStatus
    {
        Active = 1,
        Inactive = 2,
        Blocked = 3
    }

    public enum ServiceStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Inactive = 4,
        Active = 5
    }

    public enum BoostAdStatus
    {
        Paid = 1,
        Pending = 2,
        Unpaid = 3
    }

    public enum PaymentStatus
    {
        Paid = 1,
        Unpaid = 2,
        Failed = 3,
        Pending = 4
    }

    public enum BookingStatus
    {
        Pending = 1,
        Active = 2,
        Cancelled = 3,
        Completed = 4
    }

}
