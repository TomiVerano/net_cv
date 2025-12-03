namespace net_cv.Models
{
    public class Education
    {
        public string Degree { get; set; } = string.Empty;
        public string Institution { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;

        // Change Details from string to a list of strings
        public List<string> Details { get; set; } = new List<string>();
    }
}

