namespace EShopClaude.Web;

public class CatalogClient(HttpClient http)
{
    // Throws on any unsuccessful response, so the page fails instead of showing an empty list.
    public async Task<List<CatalogProduct>> GetProductsAsync() =>
        (await http.GetFromJsonAsync<List<CatalogProduct>>("/products"))!;
}
