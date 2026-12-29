# EShopClaude: project document

## 1. Goal and scope

EShopClaude is a minimal e-commerce demo built on the Aspire starter solution in `source/`. It shows agentic coding with microservices: small scope, few tokens, fast delivery.

A shopper can:

1. List products
2. Add a product to the cart
3. Check out
4. See the order
5. List past orders

When two designs both work, choose the one with less code. Add nothing that this document doesn't ask for.

## 2. Architecture

| Aspire resource | Project | Data store | Calls |
|---|---|---|---|
| `webfrontend` | `EShopClaude.Web` (existing) | none | all three APIs |
| `catalog-api` | `Catalog.Api` | PostgreSQL `catalogdb` | nothing |
| `basket-api` | `Basket.Api` | Redis | `catalog-api`, `ordering-api` |
| `ordering-api` | `Ordering.Api` | PostgreSQL `orderingdb` | nothing |

- One PostgreSQL server (`postgres`) hosts both databases. One Redis instance (`redis`) holds the baskets.
- pgAdmin runs next to the PostgreSQL server, added with `WithPgAdmin()` in the AppHost. Open it from the Aspire dashboard to see the data in `catalogdb` and `orderingdb`. It is a viewing tool only; no service depends on it.
- Services communicate only by synchronous HTTP, using service discovery (for example `https+http://catalog-api`).
- A service never reads another service's data store.
- Each service defines its own request and response types. There is no shared contracts project.
- Only `webfrontend` has external HTTP endpoints.
- In the AppHost, each project references and waits for the resources it uses.
- The containers have no data volumes. Every AppHost run starts with the seeded products, an empty cart and no orders.

### Technical choices

- All projects stay on `net10.0`. Aspire packages match the AppHost version, currently 17.0.2.
- The APIs are minimal APIs. Like the starter's `ApiService`, each uses `AddServiceDefaults()`, `AddProblemDetails()`, `UseExceptionHandler()` and `MapDefaultEndpoints()`.
- Catalog and Ordering use EF Core with PostgreSQL. `EnsureCreated` creates the tables at startup; there are no migrations.
- Basket stores JSON through `IDistributedCache`, backed by Redis.

### One change to the Aspire defaults

The default HTTP handler retries failed or slow calls, including POST. That could create two orders or add an item twice. In `EShopClaude.ServiceDefaults/Extensions.cs`, turn off retries for unsafe methods:

```csharp
http.AddStandardResilienceHandler(options => options.Retry.DisableForUnsafeHttpMethods());
```

GET calls still retry. This is the only resilience change.

### Failure handling

There are no fallbacks. A failed call becomes the standard `500` error, and nothing is undone.

| Scenario | Expected behaviour | Data afterwards |
|---|---|---|
| Catalog down while browsing | the Products page fails with the standard `500` error once the GET retries have run out; no cached or partial list | browsing works again when Catalog is back |
| Catalog down on add to cart | `204`; adding never calls Catalog.Api | the product is in the cart |
| Catalog down on viewing the cart | `500` once the GET retries have run out | cart unchanged |
| Redis down at checkout | `500` | no order; checkout doesn't change the cart |
| Ordering down at checkout | `500`, without a retry | no order; cart unchanged |
| Double checkout click | both requests can return `200`, each with its own order ID | there can be two identical orders; the cart is empty |

The double checkout click is a known limit that we accept (see section 9).

## 3. Catalog.Api

Owns the products. It is read-only and has no stock.

**Product:** `Id` (int), `Name`, `Description`, `Price` (decimal)

At startup, if the table is empty, it adds about eight products.

| Endpoint | Success | Error |
|---|---|---|
| `GET /products` | `200`, array of products ordered by ID | none |
| `GET /products/{id}` | `200`, one product | `404` if the ID is unknown |

```json
{ "id": 1, "name": "Mechanical Keyboard", "description": "Compact, 75% layout", "price": 89.90 }
```

## 4. Basket.Api

Owns the baskets and runs checkout.

**Stored in Redis:** one entry per user, with key `basket:{userId}` and no expiry. It holds only product IDs and quantities:

```json
{ "items": [ { "productId": 1, "quantity": 2 } ] }
```

Names and prices are **never stored** here. They come from Catalog.Api each time a basket is viewed or checked out, with one `GET /products/{id}` call per line.

| Endpoint | Body | Success | Error |
|---|---|---|---|
| `GET /baskets/{userId}` | none | `200`, basket with names, prices and total | none; an unknown user gets an empty basket |
| `POST /baskets/{userId}/items` | `{ "productId": 1 }` | `204`; adds the product, or raises its quantity by 1 | `400` if the body is malformed or has no `productId` |
| `DELETE /baskets/{userId}/items/{productId}` | none | `204`; removes the whole line | none; also `204` if the line isn't there |
| `POST /baskets/{userId}/checkout` | none | `200`, `{ "orderId": "..." }` | `400` if the basket is empty |

`GET /baskets/{userId}` returns:

```json
{
  "items": [
    { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }
  ],
  "total": 179.80
}
```

### The demo user

There is no login. The storefront holds one constant, `"demo"`, and passes it as `{userId}`. The APIs accept any user ID and never mention `demo`. All browsers therefore share one cart.

## 5. Ordering.Api

Owns the orders. An order never changes after it is created, so it has no status.

- **Order:** `Id` (GUID), `UserId`, `CreatedAt` (UTC), `Total` (decimal), `Lines`
- **Order line:** `ProductId`, `ProductName`, `UnitPrice`, `Quantity`

Names and prices are **copies made at checkout**, so later catalog changes don't affect past orders. Ordering.Api never calls Catalog.Api.

| Endpoint | Called by | Success | Error |
|---|---|---|---|
| `POST /orders` | `basket-api` only | `201`, `{ "id": "..." }` | none |
| `GET /orders/{id}` | `webfrontend` | `200`, the order | `404` if the ID is unknown |
| `GET /orders?userId={userId}` | `webfrontend` | `200`, array of the user's orders, newest first | `400` if `userId` is missing |

`POST /orders` receives:

```json
{
  "userId": "demo",
  "lines": [
    { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }
  ]
}
```

Ordering.Api sets the ID and date and calculates the total. `GET /orders/{id}` returns:

```json
{
  "id": "0b0e5c1e-6d0b-4b53-9a55-0d4f6f2f7c11",
  "userId": "demo",
  "createdAt": "2026-12-28T10:15:00Z",
  "total": 179.80,
  "lines": [
    { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }
  ]
}
```

`GET /orders?userId={userId}` returns an array of orders in that same shape, including their lines. A user with no orders gets an empty array.

## 6. Checkout flow

1. The shopper presses **Checkout** on the cart page.
2. Web calls `POST /baskets/demo/checkout`.
3. Basket.Api loads the basket from Redis. If it is empty, it returns `400` and stops.
4. Basket.Api gets the current name and price of each product from Catalog.Api.
5. Basket.Api calls `POST /orders` on Ordering.Api.
6. Basket.Api deletes the basket, only after the order has been created.
7. Basket.Api returns the order ID, and Web redirects to `/orders/{id}`.

The shopper pays the price at the moment of checkout, even if the cart page showed an older one. The order page shows what was charged.

If any call fails, checkout fails with an error and nothing is undone.

## 7. Storefront

| Page | Route | Shows | Actions |
|---|---|---|---|
| Products (home) | `/` | name, description and price of every product | **Add to cart** → goes to `/cart` |
| Cart | `/cart` | lines, quantities and total, or "Your cart is empty" | **Remove** → stays on `/cart`; **Checkout** → goes to `/orders/{id}` |
| Order | `/orders/{id}` | order ID, date, lines and total, or "Order not found" | link back to the products |
| Orders | `/orders` | product names and total of each order, newest first, or "No orders yet" | link from each order to `/orders/{id}` |

- The menu has three links: Products, Cart and Orders.
- Pages use static server rendering. Every action is a form post followed by a redirect, so refreshing a page never repeats the action.
- Forms generated in a loop each need a unique form name, for example `add-{productId}`.
- Don't use output caching: cart pages must always be current.
- Checkout is hidden when the cart is empty.
- Web has one typed HTTP client per API.

## 8. Testing

`EShopClaude.Tests` has one end-to-end test. It uses `Aspire.Hosting.Testing` to start the whole AppHost, so it needs Docker. Through the APIs, it:

1. gets the products and adds one to the basket twice
2. checks out
3. gets the order, and checks the product name, quantity 2, unit price and total
4. checks that the basket is now empty

## 9. Left out on purpose

- Login, identity, payments and deployment
- API gateway, message broker and events
- Extra retries, fallbacks, compensation and idempotency
- Stock, product images, categories, product detail page, search and paging
- Creating, editing or deleting products
- Setting a quantity directly, cart badge and basket expiry
- Order status, shipping details and cancellation
- Paging, sorting options and extra filters in the order list
- Migrations and data volumes
- Redis Insight and `.http` files
- Unit tests

### Known limits we accept

- If creating the order succeeds but its response is lost or deleting the basket fails, the cart stays full. Checking out again creates a second order.
- Two simultaneous changes to the same basket can overwrite each other.
- Two simultaneous checkouts of the same basket, such as a double click on **Checkout**, can both succeed and create two orders. Nothing locks the basket between loading and deleting it.

## 10. Build order

Each step ends with a solution that builds.

1. **Clean up:** remove `EShopClaude.ApiService`, the Weather and Counter pages, `WeatherApiClient`, `WeatherForecastTests`, output caching and the related menu links and references. Change ".NET 11" to ".NET 10" in the README. Turn off retries for unsafe methods.
2. **Catalog.Api:** add PostgreSQL with pgAdmin, `catalogdb`, the seeded products, both endpoints and the Products page without its button.
3. **Ordering.Api:** add `orderingdb`, both endpoints and the Order page.
4. **Basket.Api:** add Redis, the four endpoints, the Cart page and the **Add to cart** button.
5. **Test:** add the end-to-end test, then click through the full journey once in the storefront.

New projects go in `source/Catalog.Api`, `source/Basket.Api` and `source/Ordering.Api`, and are added to `source/EShopClaude.sln`.

## 11. Assumptions

These points were not discussed in the interview. Change them here before building if they are wrong.

- Product IDs are integers and order IDs are GUIDs.
- Prices are in US dollars, stored with two decimals.
- There are about eight seeded products, and their theme is free to choose.
- Baskets never expire.
- Adding to the basket doesn't check that the product exists, because the storefront only offers real products.
- Dates are stored and shown in UTC.
- The existing `EShopClaude.*` projects keep their names; only the new services use the short names.
