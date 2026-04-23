using FitnessBookingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessBookingSystem.Data
{
    public class FitnessBookingDbContext : DbContext
    {
        public FitnessBookingDbContext(DbContextOptions<FitnessBookingDbContext> options) : base(options)
        {
        }

        public DbSet<FitnessClass> FitnessClasses { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FitnessClass>()
                .HasMany(fc => fc.Bookings)
                .WithOne(b => b.FitnessClass)
                .HasForeignKey(b => b.FitnessClassId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
