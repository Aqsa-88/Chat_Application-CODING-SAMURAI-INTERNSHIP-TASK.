namespace Elite_Services_Hub.ViewModel
{
    public class CategoryViewModel
    {
    
            public Guid CategoryId { get; set; }
            public string CategoryName { get; set; }
            public DateTime CreatedAt { get; set; }

           // public string AdminId { get; set; }
          

            // Optional: count of services in the category
            // public int ServiceCount { get; set; }
       

    }
    public class CategoryResponseViewModel
    
    {

        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string AdminId { get; set; }


        // Optional: count of services in the category
        // public int ServiceCount { get; set; }


    }
}
