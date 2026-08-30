namespace Conference_Rooms_Api.DTOs;

// ---------- Запросы ----------
public record CreateRoomRequest(string Name, int Capacity, decimal BaseHourlyRate, List<ServiceItem> Services);

public record ServiceItem(string Name, decimal Price);

public record UpdateRoomRequest(string? Name, int? Capacity, decimal? BaseHourlyRate, List<ServiceItem>? Services);

public record SearchRoomsRequest(DateTime StartsAt, DateTime EndsAt, int RequiredCapacity);

public record CreateBookingRequest(Guid RoomId, DateTime StartsAt, int DurationHours, List<string> ServiceNames);

