namespace HotelMini.DTOs
{
    public class CreatePaymentDto
    {
        public int BookingId { get; set; }

        public decimal Amount { get; set; }

        public string Provider { get; set; }

        public string PaymentMethod { get; set; }

        public string TransactionCode { get; set; }

        public string PaymentStatus { get; set; }
    }
}