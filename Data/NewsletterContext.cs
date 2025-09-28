using Microsoft.EntityFrameworkCore;
using NewsletterApp.Models;

namespace NewsletterApp.Data
{
    // EF Core DbContext for managing subscribers
    public class NewsletterContext : DbContext
    {
        public NewsletterContext(DbContextOptions<NewsletterContext> options) : base(options) { }

        public DbSet<Subscriber> Subscribers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Ensure email is unique
            modelBuilder.Entity<Subscriber>()
                .HasIndex(s => s.Email)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}
