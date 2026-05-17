using Microsoft.EntityFrameworkCore;
using OneriSistemi.Models;

namespace OneriSistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Content> Contents { get; set; }
        public DbSet<UserList> UserLists { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Content>()
                .Property(c => c.AverageScore)
                .HasPrecision(3, 1);
        }
    }
}