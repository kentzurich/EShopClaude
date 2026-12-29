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

// Return 400 for a bad request in Development too, instead of throwing.
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.MapGet("/", () => "Basket API is running.");

app.MapGet("/baskets/{userId}", async (string userId, IDistributedCache cache, CatalogClient catalog) =>
{
    var basket = await LoadBasketAsync(cache, userId);

    var response = new BasketResponse();
    foreach (var item in basket.Items)
    {
        var product = await catalog.GetProductAsync(item.ProductId);
        response.Items.Add(new BasketItemResponse
        {
            ProductId = item.ProductId,
            ProductName = product.Name,
            UnitPrice = product.Price,
            Quantity = item.Quantity
        });
    }

    response.Total = response.Items.Sum(i => i.UnitPrice * i.Quantity);

    return response;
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

app.MapDefaultEndpoints();

app.Run();

static async Task<Basket> LoadBasketAsync(IDistributedCache cache, string userId) =>
    await cache.GetStringAsync($"basket:{userId}") is { } json
        ? JsonSerializer.Deserialize<Basket>(json, JsonSerializerOptions.Web)!
        : new Basket();

// No expiry options, so a basket never expires.
static Task SaveBasketAsync(IDistributedCache cache, string userId, Basket basket) =>
    cache.SetStringAsync($"basket:{userId}", JsonSerializer.Serialize(basket, JsonSerializerOptions.Web));
