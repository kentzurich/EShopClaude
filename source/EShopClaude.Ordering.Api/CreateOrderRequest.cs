namespace EShopClaude.Ordering.Api;

public class CreateOrderRequest
{
    public required string UserId { get; set; }
    public required List<OrderLine> Lines { get; set; }
}
