using ConferenceRoomBookingSystem.Data;
using ConferenceRoomBookingSystem.Models;

namespace ConferenceRoomBookingSystem
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Rooms
            if (!context.Rooms.Any())
            {
                context.Rooms.AddRange(
                    new Room { Name = "Room A" },
                    new Room { Name = "Room B" },
                    new Room { Name = "Room C" }
                );
            }

            // Users
            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User { Name = "Alice", Email = "alice@example.com" },
                    new User { Name = "Bob", Email = "bob@example.com" },
                    new User { Name = "Charlie", Email = "charlie@example.com" }
                );
            }

            context.SaveChanges();
        }
    }
}
