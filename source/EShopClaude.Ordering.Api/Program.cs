using EShopClaude.Ordering.Api;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<OrderingDbContext>("orderingdb");

// Add services to the container.
builder.Services.AddProblemDetails();

var app = builder.Build();

// Create the tables before the app accepts requests.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<OrderingDbContext>().Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.MapGet("/", () => "Ordering API is running.");

app.MapDefaultEndpoints();

app.Run();
