using Nest;

namespace Search_API.Models
{
    public class Hotel
    {
        public string Name { get; set; }
        public string City { get; set; }
        public int Rating { get; set; }
        public int Price { get; set; }
        public string UserId { get; set; }
        public string Id { get; set; }
    }
}
