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
}
