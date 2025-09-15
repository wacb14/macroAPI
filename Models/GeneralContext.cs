using Microsoft.EntityFrameworkCore;

namespace macroAPI.Models
{
    public class GeneralContext(DbContextOptions<GeneralContext> options) : DbContext(options)
    {
        public DbSet<User> User { get; set; }
        public DbSet<UserProfile> UserProfile { get; set; }
        public DbSet<Food> Food { get; set; }
        public new DbSet<Entry> Entry { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //-- Relations
            modelBuilder.Entity<UserProfile>().HasOne(up => up.User).WithOne(u => u.UserProfile);
            modelBuilder.Entity<Food>().HasOne(f => f.User).WithMany(u => u.Food);
            modelBuilder.Entity<Entry>().HasOne(e => e.User).WithMany(u => u.Entry);
            modelBuilder.Entity<Entry>().HasOne(e => e.Food).WithMany(u => u.Entry);

            //-- Default values
            modelBuilder.Entity<User>().Property(u => u.CreatedAt).HasDefaultValue(DateTime.Now);
            modelBuilder.Entity<User>().Property(u => u.UpdatedAt).HasDefaultValue(DateTime.Now);
            modelBuilder.Entity<UserProfile>().Property(up => up.CreatedAt).HasDefaultValue(DateTime.Now);
            modelBuilder.Entity<UserProfile>().Property(up => up.UpdatedAt).HasDefaultValue(DateTime.Now);
            modelBuilder.Entity<Food>().Property(f => f.CreatedAt).HasDefaultValue(DateTime.Now);
            modelBuilder.Entity<Food>().Property(f => f.UpdatedAt).HasDefaultValue(DateTime.Now);
            modelBuilder.Entity<Entry>().Property(e => e.CreatedAt).HasDefaultValue(DateTime.Now);
            modelBuilder.Entity<Entry>().Property(e => e.UpdatedAt).HasDefaultValue(DateTime.Now);
        }
    }
}