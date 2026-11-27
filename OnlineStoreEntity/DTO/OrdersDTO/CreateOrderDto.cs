namespace OnlineStoreEntity.DTO.OrdersDTO
{
    public class CreateOrderDto
    {
        public int CustomerId { get; set; }
        public string ShippingAddress { get; set; } = null!;
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
