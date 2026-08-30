namespace ConferenceRoomsApi.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int ConferenceRoomId { get; set; }
        public ConferenceRoom ConferenceRoom { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<Service> Services { get; set; } = new();
        public decimal TotalCost { get; set; }
    }
}
