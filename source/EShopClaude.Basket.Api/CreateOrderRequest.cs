namespace EShopClaude.Basket.Api;

public class CreateOrderRequest
{
    public required string UserId { get; set; }
    public required List<BasketItemResponse> Lines { get; set; }
}
