# basket-api 03: View basket

**Status:** Not started

## Goal

Show a shopper their basket with current names, prices and a total. Basket.Api stores only IDs and quantities, so it gets the rest from Catalog.Api on each view. The Catalog client is part of this spec because a client without a caller shows no behaviour.

## Depends on

- basket-api 02: Remove item
- catalog-api 04: Get product

## Scope

- [ ] AppHost: `basket-api` references and waits for `catalog-api`.
- [ ] Typed Catalog client using service discovery (`https+http://catalog-api`), with its own response type.
- [ ] `GET /baskets/{userId}` returns `200` with `items` (`productId`, `productName`, `unitPrice`, `quantity`) and `total`.
- [ ] Make one `GET /products/{id}` call per line.
- [ ] An unknown user gets `200` with an empty basket and total 0.

## Explicit non-goals

- No storing or caching of names or prices.
- No shared contracts project.
- No fallback when Catalog.Api is unavailable.
- No changes to Catalog.Api.
- No checkout (basket-api 04).

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] A basket with two products returns `200` with the current names and prices and the correct total.
- [ ] An unknown user returns `200` with no items and total 0.
- [ ] The dashboard trace for the two-product basket shows one Catalog.Api call per line.
- [ ] `redis-cli` still shows only product IDs and quantities.

## References
