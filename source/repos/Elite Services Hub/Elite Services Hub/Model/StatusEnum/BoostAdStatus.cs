namespace Elite_Services_Hub.Model
{
    public class BoostAdStatus
    {
        public int BoostAdStatusId { get; set; }
        public string Name { get; set; }
        public ICollection<BoostAd> BoostAds { get; set; }
    }
}
