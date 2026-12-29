# basket-api 04: Checkout

**Status:** Done (3f6da170519f1aec3d787357d1253104ff94cb76)

## Goal

Turn a basket into an order at current prices, then empty the basket. Creating the order and deleting the basket are one spec because an order that leaves its basket full would invite a duplicate order.

## Depends on

- basket-api 03: View basket
- ordering-api 03: Get order
- ordering-api 04: List orders (used only by the checks below)
- The retry fix in `ServiceDefaults` (open from `PLAN.md` step 1.1). Without it, a retried `POST /orders` could create two orders. It changes a shared project, so it needs its own branch.

## Context

- `EShopClaude.Basket.Api` adds a product to a basket, removes a line and returns the basket with current names, prices and a total. Nothing turns a basket into an order yet.
- `Program.cs` already has the local function `LoadBasketAsync`, which returns an empty basket for a user without an entry. Reuse it.
- The handler of `GET /baskets/{userId}` builds one `BasketItemResponse` per line with `CatalogClient`, which throws on any unsuccessful response. Checkout needs the same lines, so this spec moves that loop into a local function that both handlers call.
- Ordering.Api saves an order at `POST /orders` and returns `201` with `{ "id": "..." }`. It sets the ID and date and calculates the total itself.
- In the AppHost, `basket-api` references and waits for `redis` and `catalog-api`. The `ordering-api` resource is defined after `basket-api` and isn't kept in a variable yet.
- Basket.Api finds Ordering.Api through the AppHost reference, under the name `ordering-api`. No address goes in `appsettings`. `AddServiceDefaults()` already turns on service discovery and resilience for every HTTP client, so this spec adds no package.
- Nothing calls this endpoint yet. The storefront will, from `PLAN.md` step 5.3.

## Scope

- [x] AppHost: `basket-api` references and waits for `ordering-api`.
- [x] Typed Ordering client using service discovery (`https+http://ordering-api`), with its own request and response types.
- [x] `POST /baskets/{userId}/checkout` loads the basket, gets current names and prices from Catalog.Api, creates the order, then deletes the basket.
- [x] Return `200` with `{ "orderId": "..." }`.
- [x] Return `400` with an empty body if the basket is empty, without calling another service.
- [x] If any call to Catalog.Api or Ordering.Api fails, checkout fails with `500` and the basket keeps its items.

## Response

`POST /baskets/{userId}/checkout` takes the user ID in the path and has no request body. It returns `200` and one JSON object:

```json
{ "orderId": "0b0e5c1e-6d0b-4b53-9a55-0d4f6f2f7c11" }
```

`orderId` is a `Guid`: the `id` that Ordering.Api returned.

| Case | Result | Basket afterwards |
|---|---|---|
| The order is created | `200` with the order ID | the Redis entry `basket:{userId}` is deleted |
| The user has no entry, or the basket has no lines | `400` with an empty body, without calling another service | unchanged |
| Catalog.Api returns `404` for a line, or is unavailable | the standard `500` problem details, and no order is created | unchanged |
| Ordering.Api fails or is unavailable | the standard `500` problem details | unchanged |

Basket.Api sends this to `POST /orders`:

```json
{
  "userId": "demo",
  "lines": [
    { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }
  ]
}
```

| Class in Basket.Api | Field | C# type | Source |
|---|---|---|---|
| `CreateOrderRequest` | `UserId` | `string` | the path |
| `CreateOrderRequest` | `Lines` | `List<BasketItemResponse>` | one item per stored line, with the current name and price |
| `CreateOrderResponse` | `Id` | `Guid` | `id` from Ordering.Api |

- The lines reuse the existing `BasketItemResponse` class, which already has exactly the fields Ordering.Api expects. There is no separate class for an order line.
- Prices are read again at checkout. The order can therefore cost more or less than the basket showed earlier.
- There is no database schema, and Redis keeps the shape from basket-api 01.

## Tasks

1. In the AppHost, define `ordering-api` before `basket-api` and keep it in a variable. Make `basket-api` reference and wait for it.
2. Add `CreateOrderRequest`, `CreateOrderResponse` and `OrderingClient`, a typed HTTP client with one method that posts an order to `/orders` and returns its ID. An unsuccessful response throws.
3. In `Program.cs`, register `OrderingClient` with the base address `https+http://ordering-api`.
4. In `Program.cs`, move the loop that builds the priced lines out of the `GET /baskets/{userId}` handler into a local function. The response of that endpoint doesn't change.
5. Map `POST /baskets/{userId}/checkout` to a handler that loads the basket, returns `400` if it has no lines, builds the priced lines, creates the order, removes the Redis entry, and returns `200` with the order ID.
6. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Basket.Api/CreateOrderRequest.cs` (new)
- `source/EShopClaude.Basket.Api/CreateOrderResponse.cs` (new)
- `source/EShopClaude.Basket.Api/OrderingClient.cs` (new)
- `source/EShopClaude.Basket.Api/Program.cs`
- `source/EShopClaude.AppHost/AppHost.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No undoing, extra retries, fallbacks or idempotency.
- No payment, message broker or events.
- No changes to Ordering.Api, Catalog.Api or `ServiceDefaults`.
- No storefront page.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, in the same PowerShell window and on a fresh `aspire run`, so that Redis and the orders start empty and the catalog has its seeded prices.

- [x] The retry fix is in place: `Select-String -Path source/EShopClaude.ServiceDefaults/Extensions.cs -Pattern DisableForUnsafeHttpMethods` prints one line.
- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] `curl.exe -i http://localhost:5472/health` returns `200` and `Healthy`.
- [x] Define two helpers. The last two lines print exactly one container name and `PONG`:

  ```powershell
  function Add-TestItem($user, $productId) {
    (Invoke-WebRequest -UseBasicParsing -Method Post -Uri "http://localhost:5472/baskets/$user/items" -ContentType 'application/json' -Body "{ `"productId`": $productId }").StatusCode
  }
  # Runs redis-cli in the container with its password. The plain port is 6380 if Aspire turned on TLS, otherwise 6379.
  function Invoke-Redis {
    docker exec $redis sh -c 'export REDISCLI_AUTH=$REDIS_PASSWORD; p=6380; redis-cli -p $p ping >/dev/null 2>&1 || p=6379; redis-cli -p $p $0 $@' @args
  }
  $redis = docker ps --filter "name=^redis-" --format "{{.Names}}"; $redis
  Invoke-Redis PING
  ```

- [x] Running `Add-TestItem 'cart-a' 1` twice and then `Add-TestItem 'cart-a' 2` once prints `204` each time, and `curl.exe -i http://localhost:5472/baskets/cart-a` still returns `200` and the same response as in basket-api 03:

  ```json
  {"items":[{"productId":1,"productName":"Mechanical Keyboard","unitPrice":89.90,"quantity":2},{"productId":2,"productName":"Wireless Mouse","unitPrice":39.50,"quantity":1}],"total":219.30}
  ```

- [x] Checkout uses current prices. In pgAdmin's Query Tool, connected to `catalogdb`, run `UPDATE "Products" SET "Price" = 99.90 WHERE "Id" = 1;`. Then check out and read the order from Ordering.Api:

  ```powershell
  $checkout = Invoke-WebRequest -UseBasicParsing -Method Post -Uri http://localhost:5472/baskets/cart-a/checkout
  $checkout.StatusCode
  $checkout.Content
  $orderId = ($checkout.Content | ConvertFrom-Json).orderId
  curl.exe -i "http://localhost:5473/orders/$orderId"
  ```

  The first lines print `200` and `{"orderId":"..."}` with a GUID. The last command returns `200` and an order with that GUID as `id`, `userId` `cart-a`, `total` `239.30` and exactly these two lines, in any order:

  | productId | productName | unitPrice | quantity |
  |---|---|---|---|
  | 1 | Mechanical Keyboard | 99.90 | 2 |
  | 2 | Wireless Mouse | 39.50 | 1 |

- [x] The basket is gone: `Invoke-Redis EXISTS basket:cart-a` prints `0`, and `curl.exe http://localhost:5472/baskets/cart-a` returns `{"items":[],"total":0}`.
- [x] On the dashboard's Traces page, the trace for that `POST /baskets/{userId}/checkout` spans `basket-api`, `catalog-api` and `ordering-api`. It contains exactly two calls to `catalog-api` (`/products/1` and `/products/2`), followed by exactly one `POST` to `ordering-api`.
- [x] Checking out the same basket again, now empty, returns `400` with `Content-Length: 0`: `curl.exe -i -X POST http://localhost:5472/baskets/cart-a/checkout`. The newest checkout trace has no call to `catalog-api` or `ordering-api`.
- [x] A basket whose last line was removed also counts as empty. `Add-TestItem 'cart-b' 1` prints `204`, `curl.exe -i -X DELETE http://localhost:5472/baskets/cart-b/items/1` returns `204`, `curl.exe -i -X POST http://localhost:5472/baskets/cart-b/checkout` returns `400`, and `curl.exe http://localhost:5473/orders?userId=cart-b` returns `[]`.
- [x] A product that Catalog.Api doesn't know stops the checkout. `Add-TestItem 'cart-c' 9999` prints `204`, and `curl.exe -i -X POST http://localhost:5472/baskets/cart-c/checkout` returns `500` and `Content-Type: application/problem+json`. `Invoke-Redis HGET basket:cart-c data` still prints `{"items":[{"productId":9999,"quantity":1}]}`, and `curl.exe http://localhost:5473/orders?userId=cart-c` returns `[]`.
- [x] A failed order keeps the basket. `Add-TestItem 'cart-d' 2` prints `204`. Stop `ordering-api` in the dashboard. `curl.exe -i -X POST http://localhost:5472/baskets/cart-d/checkout` returns `500` and `Content-Type: application/problem+json`, possibly after several seconds. `Invoke-Redis HGET basket:cart-d data` still prints `{"items":[{"productId":2,"quantity":1}]}`, and the trace shows only one `POST` attempt to `ordering-api`.
- [x] Start `ordering-api` again in the dashboard. Once it is healthy, the same checkout of `cart-d` returns `200` and an order ID, `curl.exe http://localhost:5473/orders?userId=cart-d` returns exactly one order with `total` `39.50`, and `Invoke-Redis EXISTS basket:cart-d` prints `0`.
- [x] `Select-String -Path source/EShopClaude.Basket.Api/*.cs -Pattern demo` prints nothing.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (service discovery, separate types per service and the change to the retry defaults), section 4 (Basket.Api), section 5 (`POST /orders`), section 6 (checkout flow) and section 9 (left out on purpose, including the accepted limit on duplicate orders).
- [PLAN.md](../../PLAN.md): step 1.1 (the open retry fix), step 3.3 (Basket.Api), step 4 (service communication) and step 5.3 (the page that will use this).
