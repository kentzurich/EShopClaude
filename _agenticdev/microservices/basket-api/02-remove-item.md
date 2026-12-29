# basket-api 02: Remove item

**Status:** Done (85a05ca3e147ce3937251d4b07fa62ae1c904238)

## Goal

Let a shopper take a product out of their basket.

## Depends on

- basket-api 01: Add item

## Context

- `EShopClaude.Basket.Api` adds a product to a user's basket at `POST /baskets/{userId}/items`. Nothing can take a product out yet.
- `Program.cs` already has two local functions, `LoadBasketAsync` and `SaveBasketAsync`. The first returns an empty basket for a user without an entry. Reuse both.
- In the AppHost, `basket-api` already references and waits for `redis`, which supplies the connection string under the name `redis`. This spec changes nothing there and adds no package.
- Nothing calls this endpoint yet. The storefront will, from `PLAN.md` step 5.2.

## Scope

- [x] `DELETE /baskets/{userId}/items/{productId}` removes the whole line, whatever its quantity, and returns `204`.
- [x] Also return `204` if the line or the basket doesn't exist.

## Data model

The stored data keeps the shape from basket-api 01: one Redis entry per user, with the key `basket:{userId}`, the JSON in the hash field `data`, and no expiry. There is no database schema.

| Case | What Redis holds afterwards |
|---|---|
| The line exists | the same basket without that line; the other lines keep their order and quantities |
| It was the last line | `{"items":[]}`; the entry stays |
| The line doesn't exist | unchanged, because nothing is written |
| The user has no entry | still no entry, because nothing is written |

- `productId` is an `int` in the route, and there is no request body.
- Success returns `204` without a body. A product ID that is not an integer doesn't match the route, so it gives `404`. An unexpected failure gives the standard `500` problem details.

## Tasks

1. In `Program.cs`, map `DELETE /baskets/{userId}/items/{productId:int}` to a handler that loads the basket, removes the product's line, saves the basket only if a line was removed, and returns `204`.
2. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Basket.Api/Program.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No lowering a quantity by 1.
- No endpoint that clears the whole basket.
- No viewing or checkout (basket-api 03 and 04).
- No deleting the Redis entry when the last line is removed.
- No protection against simultaneous changes to one basket.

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

- [x] Running `Add-TestItem 'cart-a' 1` twice and then `Add-TestItem 'cart-a' 2` once prints `204` each time, and `Invoke-Redis HGET basket:cart-a data` prints:

  ```json
  {"items":[{"productId":1,"quantity":2},{"productId":2,"quantity":1}]}
  ```

- [x] `curl.exe -i -X DELETE http://localhost:5472/baskets/cart-a/items/1` returns `204`, and `Invoke-Redis HGET basket:cart-a data` prints `{"items":[{"productId":2,"quantity":1}]}`.
- [x] Running the same `curl.exe` command again returns `204`, and the `HGET` prints the same line as before.
- [x] `curl.exe -i -X DELETE http://localhost:5472/baskets/cart-a/items/abc` returns `404`, and the `HGET` still prints the same line.
- [x] `curl.exe -i -X DELETE http://localhost:5472/baskets/cart-a/items/2` removes the last line and returns `204`, and `Invoke-Redis HGET basket:cart-a data` prints `{"items":[]}`.
- [x] `Invoke-Redis TTL basket:cart-a` prints `-1` (no expiry).
- [x] `Add-TestItem 'cart-a' 3` prints `204`, and `Invoke-Redis HGET basket:cart-a data` prints `{"items":[{"productId":3,"quantity":1}]}`, so an emptied basket can be used again.
- [x] `curl.exe -i -X DELETE http://localhost:5472/baskets/cart-b/items/1` returns `204` for a user without a basket, and `Invoke-Redis EXISTS basket:cart-b` prints `0`.
- [x] `Select-String -Path source/EShopClaude.Basket.Api/*.cs -Pattern demo` prints nothing.

## References

- [PROJECT.md](../../PROJECT.md): section 4 (Basket.Api) and section 9 (left out on purpose, including the accepted limit on simultaneous changes).
- [PLAN.md](../../PLAN.md): step 3.3 (Basket.Api) and step 5.2 (the page that will use this).
