using WebApplication1.Models;

namespace WebApplication1.Data
{
    public static class StaticData
    {
        public static List<Room> Rooms = new List<Room>
        {
            new Room { Id = 1, Name = "A-101", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
            new Room { Id = 2, Name = "A-102", BuildingCode = "A", Floor = 1, Capacity = 15, HasProjector = false, IsActive = true },
            new Room { Id = 3, Name = "B-201", BuildingCode = "B", Floor = 2, Capacity = 50, HasProjector = true, IsActive = true },
            new Room { Id = 4, Name = "B-202", BuildingCode = "B", Floor = 2, Capacity = 10, HasProjector = false, IsActive = false },
            new Room { Id = 5, Name = "C-001", BuildingCode = "C", Floor = 0, Capacity = 100, HasProjector = true, IsActive = true }
        };

        public static List<Reservation> Reservations = new List<Reservation>
        {
            new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "C# Basics", Date = DateTime.Parse("2026-05-10"), StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(11, 0, 0), Status = "confirmed" },
            new Reservation { Id = 2, RoomId = 3, OrganizerName = "Anna Nowak", Topic = "AI Workshop", Date = DateTime.Parse("2026-05-10"), StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(15, 0, 0), Status = "planned" }
        };
    }
}