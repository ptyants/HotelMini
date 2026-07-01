namespace HotelMini.DTOs
{
    public class UpdateRoomTypeDto
    {
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public string ThumbnailUrl { get; set; } = "";

        public string Amenities { get; set; } = "";

        public decimal BasePrice { get; set; }

        public int MaxAdults { get; set; }

        public int MaxChildren { get; set; }
    }
}