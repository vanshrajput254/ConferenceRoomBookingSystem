using Microsoft.EntityFrameworkCore;
using ConferenceRoomBookingSystem.Models;

namespace ConferenceRoomBookingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<User> Users { get; set; }  // <-- YE ADD KARO
        public DbSet<Notification> Notifications { get; set; }  // <-- Agar ye bhi hai to add karo

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, Name = "Conference Room A", Location = "Floor 1", Capacity = 8 },
                new Room { Id = 2, Name = "Conference Room B", Location = "Floor 2", Capacity = 10 },
                new Room { Id = 3, Name = "Conference Room C", Location = "Floor 3", Capacity = 5 }
            );
        }
    }
}
