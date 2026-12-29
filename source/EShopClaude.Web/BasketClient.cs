namespace EShopClaude.Web;

public class BasketClient(HttpClient http)
{
    // Throws on any unsuccessful response, so the page fails instead of showing an empty cart.
    public async Task<Basket> GetBasketAsync() =>
        (await http.GetFromJsonAsync<Basket>($"/baskets/{DemoUser.Id}"))!;
}
