namespace Conference_Rooms_Api.Domain
{
    //Услуга, включённая в бронирование (снимок цены на момент брони).
    public class BookingServiceItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BookingId { get; set; }
        public Booking Booking { get; set; } = null!;   
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
    }
}
