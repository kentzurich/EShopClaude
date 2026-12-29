namespace EShopClaude.Web;

public class Basket
{
    public List<BasketItem> Items { get; set; } = [];
    public decimal Total { get; set; }
}
