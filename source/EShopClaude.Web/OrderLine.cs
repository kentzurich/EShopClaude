namespace EShopClaude.Web;

public class OrderLine
{
    public required string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
