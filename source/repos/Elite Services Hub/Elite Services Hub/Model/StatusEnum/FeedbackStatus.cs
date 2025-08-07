namespace Elite_Services_Hub.Model
{
    public class FeedbackStatus
    {

        public int FeedbackStatusId { get; set; }
        public string Name { get; set; }
        public ICollection<Feedback> Feedbacks { get; set; }

    }
}
