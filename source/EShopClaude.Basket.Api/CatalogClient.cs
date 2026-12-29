namespace EShopClaude.Basket.Api;

public class CatalogClient(HttpClient http)
{
    // Throws on any unsuccessful response, including 404 for an unknown product.
    public async Task<CatalogProduct> GetProductAsync(int id) =>
        (await http.GetFromJsonAsync<CatalogProduct>($"/products/{id}"))!;
}
