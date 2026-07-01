namespace HotelMini.Models
{
    public class RoomType
    {
        public int RoomTypeId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ThumbnailUrl { get; set; }

        public string Amenities { get; set; }

        public decimal BasePrice { get; set; }

        public int MaxAdults { get; set; }

        public int MaxChildren { get; set; }

        public double AreaSize { get; set; }

        public string BedType { get; set; }

        public int TotalRooms { get; set; }

        public int AvailableRooms { get; set; }
    }
}