namespace Conference_Rooms_Api.Domain
{
    //Услуга, доступная в конкретном зале (проектор, Wi-Fi, звук).
    public class RoomService
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public Guid RoomId { get; set; }
        public Room Room { get; set; } = null!;
    }
}
