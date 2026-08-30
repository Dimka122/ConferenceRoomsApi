using Conference_Rooms_Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Conference_Rooms_Api.Data
{
    public class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            if (await db.Rooms.AnyAsync()) return;

            var roomA = new Room { Name = "Зал А", Capacity = 50, BaseHourlyRate = 2000m };
            var roomB = new Room { Name = "Зал B", Capacity = 100, BaseHourlyRate = 3500m };
            var roomC = new Room { Name = "Зал C", Capacity = 30, BaseHourlyRate = 1500m };

            foreach (var room in new[] { roomA, roomB })
            {
                room.Services.Add(new RoomService { Name = "Проектор", Price = 500m });
                room.Services.Add(new RoomService { Name = "Wi-Fi", Price = 300m });
            }
            roomB.Services.Add(new RoomService { Name = "Звук", Price = 700m });

            db.Rooms.AddRange(roomA, roomB, roomC);
            await db.SaveChangesAsync();
        }
    }
}
