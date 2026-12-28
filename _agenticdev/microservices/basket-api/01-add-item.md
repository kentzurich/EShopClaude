# basket-api 01: Add item

**Status:** Not started

## Goal

Let a shopper put a product in their basket, stored in Redis. The Redis wiring is part of this spec because nothing appears in Redis until a basket is written.

## Depends on

Nothing.

## Scope

- [ ] AppHost: `basket-api` references and waits for `redis`.
- [ ] Connect `IDistributedCache` to `redis`.
- [ ] Store each basket as JSON under the key `basket:{userId}`, with product IDs and quantities only and no expiry.
- [ ] `POST /baskets/{userId}/items` with `{ "productId": 1 }` adds the product, or raises its quantity by 1, and returns `204`.

## Explicit non-goals

- No removing items, viewing or checkout (basket-api 02, 03 and 04).
- No names or prices in Redis.
- No check that the product exists, and no call to Catalog.Api.
- No setting a quantity directly.
- No protection against simultaneous changes to one basket.
- No mention of the `demo` user in the code.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] Adding product 1 twice returns `204` both times, and `redis-cli` shows one line with quantity 2 under `basket:{userId}`.
- [ ] Adding product 2 creates a second line.
- [ ] A different user ID gets its own key.
- [ ] `redis-cli TTL` on the key returns `-1` (no expiry).

## References
