namespace HotelMini.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public string BookingCode { get; set; }

        public int CustomerId { get; set; }

        public int RoomId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public string BookingStatus { get; set; }

        public decimal TotalAmount { get; set; }

        public string Note { get; set; }
    }
}