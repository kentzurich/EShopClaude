var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres").WithPgAdmin();
var catalogdb = postgres.AddDatabase("catalogdb");
var orderingdb = postgres.AddDatabase("orderingdb");

var redis = builder.AddRedis("redis");

var catalogApi = builder.AddDotnetProject("catalog-api", "../EShopClaude.Catalog.Api/EShopClaude.Catalog.Api.csproj")
    .WithReference(catalogdb)
    .WaitFor(catalogdb)
    .WithHttpHealthCheck("/health");

var orderingApi = builder.AddDotnetProject("ordering-api", "../EShopClaude.Ordering.Api/EShopClaude.Ordering.Api.csproj")
    .WithReference(orderingdb)
    .WaitFor(orderingdb)
    .WithHttpHealthCheck("/health");

var basketApi = builder.AddDotnetProject("basket-api", "../EShopClaude.Basket.Api/EShopClaude.Basket.Api.csproj")
    .WithReference(redis)
    .WaitFor(redis)
    .WithReference(catalogApi)
    .WaitFor(catalogApi)
    .WithReference(orderingApi)
    .WaitFor(orderingApi)
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("webfrontend", "../EShopClaude.Web/EShopClaude.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithReference(catalogApi)
    .WaitFor(catalogApi)
    .WithReference(basketApi)
    .WaitFor(basketApi)
    .WithReference(orderingApi)
    .WaitFor(orderingApi)
    .WithHttpHealthCheck("/health");

builder.Build().Run();
