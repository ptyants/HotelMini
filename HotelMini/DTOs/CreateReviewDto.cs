namespace HotelMini.DTOs
{
    public class CreateReviewDto
    {
        public int BookingId { get; set; }

        public int CustomerId { get; set; }

        public int RoomId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }

        public string ImageUrl { get; set; }
    }
}