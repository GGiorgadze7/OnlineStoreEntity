namespace OnlineStoreEntity.DTO.PaymentDTO
{
    public class CreatePaymentDto
    {
        public int OrderId { get; set; }
        public int Amount { get; set; }
        public string PaymentMethod { get; set; } = null!;
    }
}
