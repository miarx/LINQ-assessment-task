using Microsoft.EntityFrameworkCore;

namespace University
{
    public class UniversityContext : DbContext
    {
        public DbSet<student> students { get; set; }
        public DbSet<course> courses { get; set; }
        public DbSet<enrollment> enrollments { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString =
                DatabaseConfig.GetConnectionString("university");

            optionsBuilder.UseNpgsql(connectionString);
        }
    }
}