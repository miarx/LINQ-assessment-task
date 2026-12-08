using Microsoft.EntityFrameworkCore;

namespace OnlineStore
{
    public class StoreContext : DbContext
    {
        public DbSet<customer> customers { get; set; }
        public DbSet<product> products { get; set; }
        public DbSet<order> orders { get; set; }
        public DbSet<order_item> order_items { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString =
                DatabaseConfig.GetConnectionString("online_store");

            optionsBuilder.UseNpgsql(connectionString);
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<order>()
                .Property(o => o.order_date)
                .HasColumnType("timestamp without time zone");
        }
    }
}