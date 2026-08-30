namespace Conference_Rooms_Api.Domain
{
    //Конференц-зал.
    public class Room
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public int Capacity { get; set; }

        //Базовая стоимость аренды за час, грн.
        public decimal BaseHourlyRate { get; set; }

        //Soft delete: сохраняем историю бронирований для отчётности.
        public bool IsActive { get; set; } = true;

        public List<RoomService> Services { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
    }
}
