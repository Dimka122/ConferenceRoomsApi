using Conference_Rooms_Api.Domain;
using Conference_Rooms_Api.DTOs;
using Conference_Rooms_Api.Exceptions;
using Conference_Rooms_Api.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;

namespace Conference_Rooms_Api.Services;

public interface IBookingService
{
    Task<BookingResponse> CreateBookingAsync(
        Guid roomId, BookingPeriod period, List<string> serviceNames, CancellationToken ct);
}

public class BookingService(AppDbContext db, IPricingService pricing) : IBookingService
{
    public async Task<BookingResponse> CreateBookingAsync(
        Guid roomId, BookingPeriod period, List<string> serviceNames, CancellationToken ct)
    {
        var room = await GetActiveRoomAsync(roomId, ct);
        var services = ResolveRequestedServices(room, serviceNames);

        // Сериализуемая транзакция — защита от гонки двойного бронирования.
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        await EnsureRoomIsFreeAsync(room.Id, period, ct);

        var breakdown = pricing.Calculate(room, period, services);

        var booking = new Booking
        {
            RoomId = room.Id,
            StartsAtUtc = period.StartsAtUtc,
            EndsAtUtc = period.EndsAtUtc,
            TotalPrice = breakdown.Total,
            PriceDetails = breakdown.Details,
            Services = services.Select(s => new BookingServiceItem { Name = s.Name, Price = s.Price }).ToList()
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        // FIX: строим ответ из локальных переменных — booking.Room не загружен, к нему не обращаемся
        return new BookingResponse(
            booking.Id, booking.RoomId, booking.StartsAtUtc, booking.EndsAtUtc,
            breakdown.Total,
            services.Select(s => s.Name).ToList(),
            breakdown.Details);
    }

    private async Task<Room> GetActiveRoomAsync(Guid roomId, CancellationToken ct)
    {
        var room = await db.Rooms
            .Include(r => r.Services)
            .FirstOrDefaultAsync(r => r.Id == roomId && r.IsActive, ct);

        return room ?? throw new RoomNotFoundException(roomId);
    }

    private static List<RoomService> ResolveRequestedServices(Room room, List<string> serviceNames)
    {
        var selected = room.Services
            .Where(s => serviceNames.Contains(s.Name, StringComparer.OrdinalIgnoreCase))
            .ToList();

        var unknown = serviceNames
            .Except(selected.Select(s => s.Name), StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (unknown.Count > 0)
            throw new ServiceNotAvailableException(room.Id, unknown);

        return selected;
    }

    private async Task EnsureRoomIsFreeAsync(Guid roomId, BookingPeriod period, CancellationToken ct)
    {
        var conflict = await db.Bookings
            .AnyAsync(b => b.RoomId == roomId &&
                           b.StartsAtUtc < period.EndsAtUtc &&
                           b.EndsAtUtc > period.StartsAtUtc, ct);

        if (conflict)
            throw new RoomConflictException(roomId);
    }
}

