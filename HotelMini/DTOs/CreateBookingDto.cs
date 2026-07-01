namespace HotelMini.DTOs
{
    public class CreateBookingDto
    {
        public string BookingCode { get; set; }

        public int CustomerId { get; set; }

        public int RoomId { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int GuestCount { get; set; }

        public decimal TotalAmount { get; set; }

        public string Note { get; set; }
        public int RoomTypeId { get; set; }
    }
}