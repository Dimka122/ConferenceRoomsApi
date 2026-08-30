namespace ConferenceRoomBooking.Exceptions;

public abstract class DomainException(string message) : Exception(message)
{
    public abstract int StatusCode { get; }
}

public sealed class RoomNotFoundException(Guid id)
    : DomainException($"Зал {id} не найден.")
{
    public override int StatusCode => StatusCodes.Status404NotFound;
}

public sealed class RoomConflictException(Guid roomId)
    : DomainException($"Зал {roomId} уже забронирован на выбранное время.")
{
    public override int StatusCode => StatusCodes.Status409Conflict;
}

public sealed class ServiceNotAvailableException(Guid roomId, List<string> names)
    : DomainException($"Услуги недоступны в зале {roomId}: {string.Join(", ", names)}.")
{
    public override int StatusCode => StatusCodes.Status400BadRequest;
}

public sealed class InvalidBookingPeriodException(string message)
    : DomainException(message)
{
    public override int StatusCode => StatusCodes.Status400BadRequest;
}

public sealed class BookingNotFoundException(Guid id)
    : DomainException($"Бронирование {id} не найдено.")
{
    public override int StatusCode => StatusCodes.Status404NotFound;
}

