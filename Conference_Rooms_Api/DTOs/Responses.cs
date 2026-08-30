namespace Conference_Rooms_Api.DTOs;

// ---------- Ответы ----------
public record RoomResponse(Guid Id, string Name, int Capacity, decimal BaseHourlyRate, List<ServiceItem> Services);

public record BookingResponse(
    Guid Id, Guid RoomId, DateTime StartsAt, DateTime EndsAt,
    decimal TotalPrice, List<string> Services, string PriceDetails);

public record CostBreakdown(decimal RoomCost, decimal ServicesCost, decimal Total, string Details);

