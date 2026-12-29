# basket-api 01: Add item

**Status:** Done (18695187954221b0be4a5e6c824e05e0bc7e5080)

## Goal

Let a shopper put a product in their basket, stored in Redis. The Redis wiring is part of this spec because nothing appears in Redis until a basket is written.

## Depends on

Nothing.

## Context

- `EShopClaude.Basket.Api` is a skeleton: a `/` endpoint, the service defaults and health checks. It already references `Aspire.StackExchange.Redis.DistributedCaching`, so this spec adds no package.
- The AppHost already defines `redis`, but `basket-api` isn't connected to it. The `redis` resource isn't kept in a variable yet.
- The connection string comes only from the AppHost. The reference to `redis` supplies it under the name `redis`, and Basket.Api asks for it by that name. Nothing goes in `appsettings`, so the API runs only through the AppHost.
- `EShopClaude.Ordering.Api/Program.cs` already sets `RouteHandlerOptions.ThrowOnBadRequest` to `false`, so that a bad request gives `400` in Development too. Do the same here.
- Nothing calls this endpoint yet. The storefront will, from `PLAN.md` step 5.2.

## Scope

- [x] AppHost: `basket-api` references and waits for `redis`.
- [x] Connect `IDistributedCache` to `redis`.
- [x] Store each basket as JSON under the key `basket:{userId}`, with product IDs and quantities only and no expiry.
- [x] `POST /baskets/{userId}/items` with `{ "productId": 1 }` adds the product, or raises its quantity by 1, and returns `204`.
- [x] A malformed body, or one without `productId`, returns `400` and stores nothing.

## Data model

There is no database schema. Redis holds one entry per user, with the key `basket:{userId}` and this JSON:

```json
{ "items": [ { "productId": 1, "quantity": 2 } ] }
```

| Field | C# type | Rules |
|---|---|---|
| `items` | `List<BasketItem>` | one item per product; a new product is added at the end |
| `productId` | `int` | as received, not checked against the catalog |
| `quantity` | `int` | 1 for a new product, then raised by 1 for each further add |

- The JSON uses camelCase names, so serialize with `JsonSerializerOptions.Web`.
- The entry is written without any expiry option, so it never expires.
- `IDistributedCache` stores each entry as a Redis hash and puts the JSON in the hash field `data`. Read it with `HGET`, not `GET`.
- The user ID is used exactly as received, including upper and lower case. A user without an entry has an empty basket.

`POST /baskets/{userId}/items` receives:

```json
{ "productId": 1 }
```

The body binds to a new `AddItemRequest` class with one required field, `ProductId` (`int`). Success returns `204` without a body. An unexpected failure gives the standard `500` problem details.

## Tasks

1. In the AppHost, keep `redis` in a variable, and make `basket-api` reference and wait for it.
2. Add the `Basket`, `BasketItem` and `AddItemRequest` classes.
3. In `Program.cs`, register `IDistributedCache` with `AddRedisDistributedCache("redis")`, and set `RouteHandlerOptions.ThrowOnBadRequest` to `false`.
4. In `Program.cs`, add two local functions: one loads a user's basket, or returns an empty one, and one saves it. Later specs reuse them.
5. Map `POST /baskets/{userId}/items` to a handler that loads the basket, adds the product or raises its quantity, saves the basket and returns `204`.
6. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Basket.Api/Basket.cs` (new)
- `source/EShopClaude.Basket.Api/BasketItem.cs` (new)
- `source/EShopClaude.Basket.Api/AddItemRequest.cs` (new)
- `source/EShopClaude.Basket.Api/Program.cs`
- `source/EShopClaude.AppHost/AppHost.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No removing items, viewing or checkout (basket-api 02, 03 and 04).
- No names or prices in Redis.
- No check that the product exists, and no call to Catalog.Api.
- No setting a quantity directly.
- No separate class or service for basket storage.
- No protection against simultaneous changes to one basket.
- No mention of the `demo` user in the code.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, in the same PowerShell window and on a fresh `aspire run`, so that Redis starts empty.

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

- [x] Running `Add-TestItem 'cart-a' 1` twice prints `204` both times, and `Invoke-Redis HGET basket:cart-a data` prints one line with quantity 2:

  ```json
  {"items":[{"productId":1,"quantity":2}]}
  ```

- [x] `Add-TestItem 'cart-a' 2` prints `204`, and `Invoke-Redis HGET basket:cart-a data` prints a second line:

  ```json
  {"items":[{"productId":1,"quantity":2},{"productId":2,"quantity":1}]}
  ```

- [x] `Add-TestItem 'cart-b' 9999` prints `204`, although product 9999 is not in the catalog. `Invoke-Redis HGET basket:cart-b data` prints `{"items":[{"productId":9999,"quantity":1}]}`, and `basket:cart-a` is unchanged.
- [x] `Invoke-Redis TTL basket:cart-a` prints `-1` (no expiry).
- [x] Both of these return `400`, the first for a missing `productId` and the second for malformed JSON:

  ```powershell
  curl.exe -i -X POST -H "Content-Type: application/json" -d '{}' http://localhost:5472/baskets/cart-c/items
  curl.exe -i -X POST -H "Content-Type: application/json" -d '{' http://localhost:5472/baskets/cart-c/items
  ```

- [x] `Invoke-Redis EXISTS basket:cart-c` prints `0`, so the bad requests stored nothing.
- [x] `Select-String -Path source/EShopClaude.Basket.Api/appsettings*.json -Pattern ConnectionStrings` prints nothing.
- [x] `Select-String -Path source/EShopClaude.Basket.Api/*.cs -Pattern demo` prints nothing.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (architecture and technical choices), section 4 (Basket.Api), section 9 (left out on purpose) and section 11 (assumptions on product IDs, basket expiry and unknown products).
- [PLAN.md](../../PLAN.md): step 2.1 (data resources and client packages), step 3.3 (Basket.Api) and step 5.2 (the page that will use this).
