using Microsoft.EntityFrameworkCore;
using Notes.Core.Entities;

namespace Notes.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserNote> Notes { get; set; }
        public DbSet<UserOtp> UserOtps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User Email Unique
            modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

            // User - Notes Relationship
            modelBuilder.Entity<UserNote>()
            .HasOne(x => x.User)
            .WithMany(x => x.Notes)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

            // User - OTP Relationship
            modelBuilder.Entity<UserOtp>()
            .HasOne(x => x.User)
            .WithMany(x => x.UserOtps)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
