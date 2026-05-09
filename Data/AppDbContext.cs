using Microsoft.EntityFrameworkCore;
using SecureAuthApp.Models;

namespace SecureAuthApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<EncryptedText> EncryptedTexts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Unique email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // User → EncryptedTexts (one-to-many)
            modelBuilder.Entity<EncryptedText>()
                .HasOne(e => e.User)
                .WithMany(u => u.EncryptedTexts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
