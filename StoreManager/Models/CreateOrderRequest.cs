public class CreateOrderRequest
{
    public List<CreateOrderItemDto> Items { get; set; } = new();
}