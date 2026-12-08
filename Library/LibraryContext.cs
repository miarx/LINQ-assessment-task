using Microsoft.EntityFrameworkCore;

namespace Library
{
    public class LibraryContext : DbContext
    {
        public DbSet<author> authors { get; set; }
        public DbSet<book> books { get; set; }
        public DbSet<loan> loans { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString =
                DatabaseConfig.GetConnectionString("library");

            optionsBuilder.UseNpgsql(connectionString);
        }
    }
}