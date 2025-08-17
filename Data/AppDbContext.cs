using Microsoft.EntityFrameworkCore;
using Wits_ehub.Models;

namespace Wits_ehub.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Consultation> Consultations { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<EventRegistration> EventRegistrations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Consultation>()
                .HasOne(c => c.User)
                .WithMany(u => u.Consultations)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade); // Optional: deletes consultations if user is deleted
        }
        
    }

}

