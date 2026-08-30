using ConferenceRoomBooking.Exceptions;

namespace ConferenceRoomBooking.Domain;

/// <summary>Value object: интервал бронирования. Инкапсулирует правило пересечения.</summary>
public readonly record struct BookingPeriod(DateTime StartsAtUtc, DateTime EndsAtUtc)
{
    public static BookingPeriod Create(DateTime startsAt, int durationHours)
    {
        if (durationHours <= 0)
            throw new InvalidBookingPeriodException("Длительность должна быть больше 0.");

        // FIX: единая точка проверки «нельзя в прошлом» — раньше была только во FluentValidation
        if (startsAt < DateTime.UtcNow)
            throw new InvalidBookingPeriodException("Нельзя бронировать в прошлом.");

        return new BookingPeriod(startsAt, startsAt.AddHours(durationHours));
    }

    /// <summary>Интервалы пересекаются, если начало одного раньше конца другого и наоборот.</summary>
    public bool Overlaps(BookingPeriod other) =>
        StartsAtUtc < other.EndsAtUtc && EndsAtUtc > other.StartsAtUtc;
}

