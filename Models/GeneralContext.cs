using Microsoft.EntityFrameworkCore;

namespace macroAPI.Models
{
    public class GeneralContext(DbContextOptions<GeneralContext> options) : DbContext(options)
    {
        public required DbSet<User> User { get; set; }
        public required DbSet<UserProfile> UserProfile { get; set; }
        public required DbSet<Food> Food { get; set; }
        public new required DbSet<Entry> Entry { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //-- Relations
            modelBuilder.Entity<UserProfile>().HasOne(up => up.User).WithOne(u => u.UserProfile);
            modelBuilder.Entity<Food>().HasOne(f => f.User).WithMany(u => u.Food);
            modelBuilder.Entity<Entry>().HasOne(e => e.User).WithMany(u => u.Entry);
            modelBuilder.Entity<Entry>().HasOne(e => e.Food).WithMany(u => u.Entry);

            //-- Default values
            modelBuilder.Entity<User>().Property(u => u.CreatedAt);
            modelBuilder.Entity<User>().Property(u => u.UpdatedAt);
            modelBuilder.Entity<UserProfile>().Property(up => up.CreatedAt);
            modelBuilder.Entity<UserProfile>().Property(up => up.UpdatedAt);
            modelBuilder.Entity<Food>().Property(f => f.CreatedAt);
            modelBuilder.Entity<Food>().Property(f => f.UpdatedAt);
            modelBuilder.Entity<Entry>().Property(e => e.CreatedAt);
            modelBuilder.Entity<Entry>().Property(e => e.UpdatedAt);
        }
    }
}