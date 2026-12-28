# basket-api 02: Remove item

**Status:** Not started

## Goal

Let a shopper take a product out of their basket.

## Depends on

- basket-api 01: Add item

## Scope

- [ ] `DELETE /baskets/{userId}/items/{productId}` removes the whole line, whatever its quantity, and returns `204`.
- [ ] Also return `204` if the line or the basket doesn't exist.

## Explicit non-goals

- No lowering a quantity by 1.
- No endpoint that clears the whole basket.
- No viewing or checkout (basket-api 03 and 04).

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] With two products in the basket, one of them at quantity 2, deleting that one returns `204`, and `redis-cli` shows only the other line.
- [ ] Deleting the same product again returns `204` and changes nothing.
- [ ] Deleting from an unknown user's basket returns `204`.

## References
