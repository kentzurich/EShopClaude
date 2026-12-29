# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Read first

EShopClaude is a deliberately minimal e-commerce demo (products → cart → checkout → order) on Aspire, built spec-first:

- `_agenticdev/PROJECT.md` is the source of truth for scope, API contracts and data shapes. Section 9 lists what is left out on purpose; don't add it.
- `_agenticdev/PLAN.md` sets the build order, with a branch name and verification for each step. It overrides the build order in `PROJECT.md` section 10.

When two designs both work, choose the one with less code. Each plan step is one feature branch from `main`, and the solution must build before merging.

## Way of working

The spec-driven delivery rules live in this file:

@_agenticdev/WOW.md

## Commands

Run from the repository root:

```powershell
dotnet build source/EShopClaude.sln
dotnet test source/EShopClaude.sln
dotnet test source/EShopClaude.sln --filter "FullyQualifiedName~TestName"   # single test

# Run the whole app with the Aspire dashboard
aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj
dotnet run --project source/EShopClaude.AppHost    # without the Aspire CLI
```

`EShopClaude.Tests` currently contains no tests. The spec calls for a single end-to-end test (plan step 6.1) and no unit tests. Docker is required to run the app and for that test.

## Architecture

`EShopClaude.AppHost/AppHost.cs` is the composition root: it defines every resource, its dependencies and its health check. Resource names (`catalog-api`, `basket-api`, `ordering-api`, `webfrontend`) double as service discovery hostnames, for example `https+http://catalog-api`.

Target design (see "Current state" for what exists):

- **Web** (Blazor) calls all three APIs through one typed HTTP client per API. It is the only project with external endpoints.
- **Basket** (Redis) orchestrates checkout: it reads current names and prices from Catalog, posts the order to Ordering, and deletes the basket only after the order is created. Baskets store product IDs and quantities only, never names or prices.
- **Catalog** and **Ordering** (EF Core, one PostgreSQL server with separate `catalogdb` and `orderingdb`) call no other service. Orders hold copies of names and prices made at checkout.

Rules that span projects:

- Services communicate by synchronous HTTP only and never read another service's store.
- Each service defines its own request and response types; there is no shared contracts project.
- Tables come from `EnsureCreated` at startup, not migrations. Containers have no data volumes, so every run starts fresh.
- Web pages use static server rendering. Every action is a form post followed by a redirect, forms generated in a loop need unique form names, and output caching is not used.
- Only Web knows the `"demo"` user constant; the APIs accept any user ID.

`EShopClaude.ServiceDefaults/Extensions.cs` applies OpenTelemetry, service discovery, HTTP resilience and health checks to every service. `/health` and `/alive` are mapped only in Development. Every API uses `AddServiceDefaults()`, `AddProblemDetails()`, `UseExceptionHandler()` and `MapDefaultEndpoints()`.

All projects target `net10.0`. Keep Aspire package versions in line with the AppHost (17.0.2) and `source/aspire.config.json`.

## Current state

Plan step 2.1 is done: the AppHost runs `postgres` (with pgAdmin, `catalogdb` and `orderingdb`) and `redis`. Specs catalog-api 01 to 04 are done: Catalog.Api connects to `catalogdb`, creates the `Products` table at startup, seeds eight products if it is empty, lists them at `GET /products` and returns one at `GET /products/{id}`. Specs ordering-api 01 to 04 are done: Ordering.Api connects to `orderingdb`, creates the empty `Orders` and `OrderLines` tables at startup, saves an order at `POST /orders`, returns one at `GET /orders/{id}` and lists a user's orders, newest first, at `GET /orders?userId={userId}`. Specs basket-api 01 to 04 are done: Basket.Api connects to `redis`, adds a product to a user's basket, or raises its quantity by 1, at `POST /baskets/{userId}/items`, removes a product's whole line at `DELETE /baskets/{userId}/items/{productId}`, returns the basket with current names and prices from Catalog.Api, plus a total, at `GET /baskets/{userId}`, and checks out at `POST /baskets/{userId}/checkout`, which creates the order in Ordering.Api at current prices and then deletes the basket. Specs web 01 to 07 are done: the Products page at `/` lists every product from Catalog.Api, with prices in the `en-US` currency format and an **Add to cart** button that adds the product through Basket.Api and redirects to `/cart`, the Cart page at `/cart` shows the demo user's basket and total from Basket.Api, with a **Remove** button that takes out a product's whole line and redirects back to `/cart` and a **Checkout** button that checks out through Basket.Api and redirects to `/orders/{id}`, or "Your cart is empty", the Order page at `/orders/{id}` shows one order from Ordering.Api as it was charged, with its date in UTC, or "Order not found" with status `404`, and the Orders page at `/orders` lists the demo user's orders from Ordering.Api, newest first, each with its total and its product names, which link to the Order page, or "No orders yet". Spec status is in `_agenticdev/microservices/README.md`. These points differ from the docs:

- The API projects are named `EShopClaude.Catalog.Api`, `EShopClaude.Basket.Api` and `EShopClaude.Ordering.Api`, not the short names in `PROJECT.md`.

Update this section as steps are completed.
