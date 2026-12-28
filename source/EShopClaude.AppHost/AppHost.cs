var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("catalog-api", "../EShopClaude.Catalog.Api/EShopClaude.Catalog.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("basket-api", "../EShopClaude.Basket.Api/EShopClaude.Basket.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("ordering-api", "../EShopClaude.Ordering.Api/EShopClaude.Ordering.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("webfrontend", "../EShopClaude.Web/EShopClaude.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health");

builder.Build().Run();
