namespace HotelMini.Models
{
    public class Room
    {
        public int RoomId { get; set; }

        public string RoomCode { get; set; }

        public int RoomTypeId { get; set; }

        public int FloorNumber { get; set; }

        public string ViewType { get; set; }

        public string Status { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}