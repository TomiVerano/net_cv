namespace net_cv.Models
{
    public class Work
    {
        public string Title { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public List<string> Description { get; set; } = new();
        public string Contact { get; set; } = string.Empty;
    }
}
