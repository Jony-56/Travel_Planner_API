namespace BLL.DTOs
{
    public class BookingDTO
    {
        public int Id { get; set; }
        public int TripId { get; set; }
        public string Type { get; set; }
        public string Details { get; set; }
        public decimal Cost { get; set; }
    }
}
