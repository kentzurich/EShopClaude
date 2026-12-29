namespace EShopClaude.Basket.Api;

public class BasketResponse
{
    public List<BasketItemResponse> Items { get; set; } = [];
    public decimal Total { get; set; }
}
