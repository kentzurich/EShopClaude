namespace EShopClaude.Basket.Api;

public class OrderingClient(HttpClient http)
{
    // Throws on any unsuccessful response, so a failed order never reaches the basket delete.
    public async Task<Guid> CreateOrderAsync(CreateOrderRequest request)
    {
        var response = await http.PostAsJsonAsync("/orders", request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CreateOrderResponse>())!.Id;
    }
}
