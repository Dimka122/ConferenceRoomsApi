using Conference_Rooms_Api.Domain;
using Conference_Rooms_Api.Data;
using Microsoft.EntityFrameworkCore;
using System;

namespace Conference_Rooms_Api.Services;

public interface IAvailabilityService
{
    Task<List<Room>> FindAvailableRoomsAsync(
        DateTime startsAt, DateTime endsAt, int requiredCapacity, CancellationToken ct);
}

public class AvailabilityService(AppDbContext db) : IAvailabilityService
{
    public Task<List<Room>> FindAvailableRoomsAsync(
        DateTime startsAt, DateTime endsAt, int requiredCapacity, CancellationToken ct) =>
        db.Rooms
          .AsNoTracking()
          .Include(r => r.Services)
          .Where(r => r.IsActive && r.Capacity >= requiredCapacity)
          .Where(r => !r.Bookings.Any(b => b.StartsAtUtc < endsAt && b.EndsAtUtc > startsAt))
          .ToListAsync(ct);
}

