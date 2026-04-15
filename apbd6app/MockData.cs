namespace apbd6app;

public static class MockData
{
    public static List<Room> Rooms = new()
    {
        new Room { Id = 1, Name = "Alpha", BuildingCode = "A", Floor = 1, Capacity = 30, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Beta", BuildingCode = "A", Floor = 1, Capacity = 15, HasProjector = false, IsActive = true },
        new Room { Id = 3, Name = "Gamma", BuildingCode = "B", Floor = 2, Capacity = 50, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "Delta", BuildingCode = "C", Floor = 0, Capacity = 10, HasProjector = false, IsActive = false }
    };

    public static List<Reservation> Reservations = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Janusz", Topic = "C# Basics", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(10,0,0), EndTime = new TimeSpan(12,0,0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 3, OrganizerName = "Marek", Topic = "Architecture", Date = new DateTime(2026, 5, 10), StartTime = new TimeSpan(09,0,0), EndTime = new TimeSpan(11,0,0), Status = "planned" }
    };
}