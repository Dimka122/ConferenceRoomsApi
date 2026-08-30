namespace Conference_Rooms_Api.Domain
{
    //Бронирование зала.
    public class Booking
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RoomId { get; set; }
        public Room Room { get; set; } = null!;

        public DateTime StartsAtUtc { get; set; }
        public DateTime EndsAtUtc { get; set; }
        public decimal TotalPrice { get; set; }
        public string PriceDetails { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public List<BookingServiceItem> Services { get; set; } = new();
    }
}
