using System.Collections.Generic;

namespace net_cv.Models
{
    public class CvModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string LinkedIn { get; set; } = string.Empty;
        public string GitHub { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;

        public List<string> Skills { get; set; } = new();
        public List<string> Languages { get; set; } = new();

        public List<Education> Education { get; set; } = new();
        public List<Work> WorkExperience { get; set; } = new();
        public List<Certificate> Certificates { get; set; } = new();
        public List<string> Achievements { get; set; } = new();
        public List<Project> Projects { get; set; } = new();
    }
}

