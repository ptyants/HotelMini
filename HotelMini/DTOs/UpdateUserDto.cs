namespace HotelMini.DTOs
{
    public class UpdateUserDto
    {
        public string FullName { get; set; }

        public string Phone { get; set; }

        public string AvatarUrl { get; set; }

        public bool IsActive { get; set; }
    }
}