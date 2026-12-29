using System.Net;

namespace EShopClaude.Web;

public class OrderingClient(HttpClient http)
{
    // Returns null if the order doesn't exist. Throws on any other unsuccessful response,
    // so a failed call never looks like a missing order.
    public async Task<Order?> GetOrderAsync(Guid id)
    {
        var response = await http.GetAsync($"/orders/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Order>();
    }
}
