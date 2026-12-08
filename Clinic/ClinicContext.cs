using Microsoft.EntityFrameworkCore;

namespace Clinic
{
    public class ClinicContext : DbContext
    {
        public DbSet<doctor> doctors { get; set; }
        public DbSet<patient> patients { get; set; }
        public DbSet<appointment> appointments { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString =
                DatabaseConfig.GetConnectionString("clinic");

            optionsBuilder.UseNpgsql(connectionString);
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<appointment>()
                .Property(a => a.appointment_date)
                .HasColumnType("timestamp without time zone");
        }
    }
}