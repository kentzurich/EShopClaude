namespace EShopClaude.Web;

public class BasketClient(HttpClient http)
{
    // Throws on any unsuccessful response, so the page fails instead of showing an empty cart.
    public async Task<Basket> GetBasketAsync() =>
        (await http.GetFromJsonAsync<Basket>($"/baskets/{DemoUser.Id}"))!;

    // Throws on any unsuccessful response, so a failed add never redirects to the cart.
    public async Task AddItemAsync(int productId)
    {
        var response = await http.PostAsJsonAsync($"/baskets/{DemoUser.Id}/items", new { productId });
        response.EnsureSuccessStatusCode();
    }

    // Throws on any unsuccessful response, so a failed remove never redirects to the cart.
    public async Task RemoveItemAsync(int productId)
    {
        var response = await http.DeleteAsync($"/baskets/{DemoUser.Id}/items/{productId}");
        response.EnsureSuccessStatusCode();
    }

    // Returns the order ID. Throws on any unsuccessful response, so a failed checkout never redirects to an order.
    public async Task<Guid> CheckoutAsync()
    {
        var response = await http.PostAsync($"/baskets/{DemoUser.Id}/checkout", null);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CheckoutResponse>())!.OrderId;
    }
}
