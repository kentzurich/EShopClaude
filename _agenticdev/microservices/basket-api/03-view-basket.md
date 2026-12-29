# basket-api 03: View basket

**Status:** Done (655d97b94765dd271167689f977c4e79196f20ab)

## Goal

Show a shopper their basket with current names, prices and a total. Basket.Api stores only IDs and quantities, so it gets the rest from Catalog.Api on each view. The Catalog client is part of this spec because a client without a caller shows no behaviour.

## Depends on

- basket-api 02: Remove item
- catalog-api 04: Get product

## Context

- `EShopClaude.Basket.Api` adds a product to a basket and removes a line, but nothing returns a basket yet. It calls no other service.
- `Program.cs` already has the local function `LoadBasketAsync`, which returns an empty basket for a user without an entry. Reuse it.
- Catalog.Api returns one product at `GET /products/{id}`, with `id`, `name`, `description` and `price`, or `404` for an unknown ID. It seeds eight products, with IDs 1 to 8.
- In the AppHost, `basket-api` references and waits for `redis` only. The `catalog-api` resource isn't kept in a variable yet.
- Basket.Api finds Catalog.Api through the AppHost reference, under the name `catalog-api`. No address goes in `appsettings`. `AddServiceDefaults()` already turns on service discovery and resilience for every HTTP client, so this spec adds no package.
- Adding an item doesn't check the catalog, so a basket can hold a product ID that Catalog.Api doesn't know.
- Nothing calls this endpoint yet. The storefront will, from `PLAN.md` step 5.2.

## Scope

- [x] AppHost: `basket-api` references and waits for `catalog-api`.
- [x] Typed Catalog client using service discovery (`https+http://catalog-api`), with its own response type.
- [x] `GET /baskets/{userId}` returns `200` with `items` (`productId`, `productName`, `unitPrice`, `quantity`) and `total`.
- [x] Make one `GET /products/{id}` call per line.
- [x] An unknown user gets `200` with an empty basket and total 0.
- [x] If any Catalog.Api call fails, including with `404` for an unknown product, the view fails with `500`.

## Response

`GET /baskets/{userId}` takes the user ID in the path and has no request body. It returns `200` and one JSON object:

```json
{
  "items": [
    { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }
  ],
  "total": 179.80
}
```

| Field | C# type | Source |
|---|---|---|
| `items` | `List<BasketItemResponse>` | one item per stored line, in the stored order |
| `productId` | `int` | Redis |
| `productName` | `string` | `name` from Catalog.Api |
| `unitPrice` | `decimal` | `price` from Catalog.Api |
| `quantity` | `int` | Redis |
| `total` | `decimal` | the sum of `unitPrice` × `quantity` over all items |

| Case | Result |
|---|---|
| The user has no entry, or the basket has no lines | `200` with `{"items":[],"total":0}`, without calling Catalog.Api |
| Catalog.Api returns `404` for a line | the standard `500` problem details |
| Catalog.Api is unavailable | the standard `500` problem details, once the default retries for GET have run out |

- From Catalog.Api, Basket.Api reads only `name` and `price`, into its own `CatalogProduct` type.
- Viewing writes nothing. Redis keeps the shape from basket-api 01, and there is no database schema.

## Tasks

1. In the AppHost, keep `catalog-api` in a variable, and make `basket-api` reference and wait for it.
2. Add `CatalogProduct`, with `Name` and `Price`, and `CatalogClient`, a typed HTTP client with one method that gets a product by ID from `/products/{id}`. An unsuccessful response throws.
3. In `Program.cs`, register `CatalogClient` with the base address `https+http://catalog-api`.
4. Add the `BasketResponse` and `BasketItemResponse` classes.
5. In `Program.cs`, map `GET /baskets/{userId}` to a handler that loads the basket, gets the product of each line, one call after another, and returns the items and the total.
6. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Basket.Api/CatalogProduct.cs` (new)
- `source/EShopClaude.Basket.Api/CatalogClient.cs` (new)
- `source/EShopClaude.Basket.Api/BasketResponse.cs` (new)
- `source/EShopClaude.Basket.Api/BasketItemResponse.cs` (new)
- `source/EShopClaude.Basket.Api/Program.cs`
- `source/EShopClaude.AppHost/AppHost.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No storing or caching of names or prices.
- No shared contracts project.
- No fallback when Catalog.Api is unavailable, and no special handling of a product it doesn't know.
- No change to the retry settings in `ServiceDefaults`.
- No changes to Catalog.Api.
- No checkout (basket-api 04).

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, in the same PowerShell window and on a fresh `aspire run`, so that Redis starts empty and the catalog has its seeded prices.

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

- [x] `curl.exe -i http://localhost:5472/baskets/cart-b` returns `200` and `{"items":[],"total":0}` for a user without a basket, and `Invoke-Redis EXISTS basket:cart-b` prints `0`.
- [x] Running `Add-TestItem 'cart-a' 1` twice and then `Add-TestItem 'cart-a' 2` once prints `204` each time, and `curl.exe -i http://localhost:5472/baskets/cart-a` returns `200`, `Content-Type: application/json` and:

  ```json
  {"items":[{"productId":1,"productName":"Mechanical Keyboard","unitPrice":89.90,"quantity":2},{"productId":2,"productName":"Wireless Mouse","unitPrice":39.50,"quantity":1}],"total":219.30}
  ```

- [x] On the dashboard's Traces page, the newest `basket-api` trace for `GET /baskets/{userId}` contains exactly two calls to `catalog-api`: one to `/products/1` and one to `/products/2`.
- [x] `Invoke-Redis HGET basket:cart-a data` prints only IDs and quantities: `{"items":[{"productId":1,"quantity":2},{"productId":2,"quantity":1}]}`.
- [x] Prices are current. In pgAdmin's Query Tool, connected to `catalogdb`, run `UPDATE "Products" SET "Price" = 99.90 WHERE "Id" = 1;`. Then `curl.exe http://localhost:5472/baskets/cart-a` shows `"unitPrice":99.90` for product 1 and `"total":239.30`.
- [x] `Add-TestItem 'cart-c' 9999` prints `204`, and `curl.exe -i http://localhost:5472/baskets/cart-c` returns `500` and `Content-Type: application/problem+json`.
- [x] Stop `catalog-api` in the dashboard. `curl.exe -i http://localhost:5472/baskets/cart-a` returns `500`, possibly after up to 30 seconds of retries, and `curl.exe -i http://localhost:5472/baskets/cart-b` still returns `200` and `{"items":[],"total":0}`.
- [x] Start `catalog-api` again in the dashboard. Once it is healthy, `curl.exe -i http://localhost:5472/baskets/cart-a` returns `200` again. If the circuit breaker is still open, wait a few seconds and repeat.
- [x] `Select-String -Path source/EShopClaude.Basket.Api/*.cs -Pattern demo` prints nothing.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (service discovery and separate types per service), section 3 (`GET /products/{id}`), section 4 (Basket.Api) and section 9 (left out on purpose, including fallbacks).
- [PLAN.md](../../PLAN.md): step 3.3 (Basket.Api), step 4 (service communication) and step 5.2 (the page that will use this).
