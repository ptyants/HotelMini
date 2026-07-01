namespace HotelMini.DTOs
{
    public class UpdateRoomDto
    {
        public string RoomCode { get; set; }

        public int RoomTypeId { get; set; }

        public int FloorNumber { get; set; }

        public string ViewType { get; set; }

        public string Status { get; set; }
    }
}