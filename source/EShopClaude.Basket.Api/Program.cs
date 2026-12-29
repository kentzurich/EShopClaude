using System.Text.Json;
using EShopClaude.Basket.Api;
using Microsoft.Extensions.Caching.Distributed;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddRedisDistributedCache("redis");

// Add services to the container.
builder.Services.AddProblemDetails();
builder.Services.AddHttpClient<CatalogClient>(client => client.BaseAddress = new("https+http://catalog-api"));
builder.Services.AddHttpClient<OrderingClient>(client => client.BaseAddress = new("https+http://ordering-api"));

// Return 400 for a bad request in Development too, instead of throwing.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.MapGet("/", () => "Basket API is running.");

app.MapGet("/baskets/{userId}", async (string userId, IDistributedCache cache, CatalogClient catalog) =>
{
    var basket = await LoadBasketAsync(cache, userId);
    var items = await GetPricedItemsAsync(catalog, basket);

    return new BasketResponse { Items = items, Total = items.Sum(i => i.UnitPrice * i.Quantity) };
});

app.MapPost("/baskets/{userId}/items", async (string userId, AddItemRequest request, IDistributedCache cache) =>
{
    var basket = await LoadBasketAsync(cache, userId);

    var item = basket.Items.Find(i => i.ProductId == request.ProductId);
    if (item is null)
    {
        basket.Items.Add(new BasketItem { ProductId = request.ProductId, Quantity = 1 });
    }
    else
    {
        item.Quantity++;
    }

    await SaveBasketAsync(cache, userId, basket);

    return Results.NoContent();
});

app.MapDelete("/baskets/{userId}/items/{productId:int}", async (string userId, int productId, IDistributedCache cache) =>
{
    var basket = await LoadBasketAsync(cache, userId);

    // Write only if a line was removed, so an unknown user doesn't get an empty entry.
    if (basket.Items.RemoveAll(i => i.ProductId == productId) > 0)
    {
        await SaveBasketAsync(cache, userId, basket);
    }

    return Results.NoContent();
});

app.MapPost("/baskets/{userId}/checkout", async (string userId, IDistributedCache cache, CatalogClient catalog, OrderingClient ordering) =>
{
    var basket = await LoadBasketAsync(cache, userId);
    if (basket.Items.Count == 0)
    {
        return Results.BadRequest();
    }

    var lines = await GetPricedItemsAsync(catalog, basket);
    var orderId = await ordering.CreateOrderAsync(new CreateOrderRequest { UserId = userId, Lines = lines });

    // Delete the basket only after the order has been created.
    await cache.RemoveAsync($"basket:{userId}");

    return Results.Ok(new { orderId });
});

app.MapDefaultEndpoints();

app.Run();

static async Task<Basket> LoadBasketAsync(IDistributedCache cache, string userId) =>
    await cache.GetStringAsync($"basket:{userId}") is { } json
        ? JsonSerializer.Deserialize<Basket>(json, JsonSerializerOptions.Web)!
        : new Basket();

// No expiry options, so a basket never expires.
static Task SaveBasketAsync(IDistributedCache cache, string userId, Basket basket) =>
    cache.SetStringAsync($"basket:{userId}", JsonSerializer.Serialize(basket, JsonSerializerOptions.Web));

// Adds the current name and price from Catalog.Api to each line, with one call per line.
static async Task<List<BasketItemResponse>> GetPricedItemsAsync(CatalogClient catalog, Basket basket)
{
    var items = new List<BasketItemResponse>();
    foreach (var item in basket.Items)
    {
        var product = await catalog.GetProductAsync(item.ProductId);
        items.Add(new BasketItemResponse
        {
            ProductId = item.ProductId,
            ProductName = product.Name,
            UnitPrice = product.Price,
            Quantity = item.Quantity
        });
    }

    return items;
}
