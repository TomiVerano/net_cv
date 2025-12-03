using Microsoft.EntityFrameworkCore;

namespace net_cv.Models
{
    public class CvDbContext : DbContext
    {
        public CvDbContext(DbContextOptions<CvDbContext> options) : base(options)
        {
        }

        public DbSet<Education> Educations { get; set; }
        public DbSet<Work> WorkExperience { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
    }
}

