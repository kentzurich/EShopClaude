# catalog-api 04: Get product

**Status:** Not started

## Goal

Let callers get one product by its ID. Basket.Api needs this to look up the current name and price of each basket line.

## Depends on

- catalog-api 03: List products

## Scope

- [ ] `GET /products/{id}` returns `200` with one product, in the same shape as the list.
- [ ] An unknown ID returns `404`.

## Explicit non-goals

- No endpoint that gets several products by ID; Basket.Api makes one call per line.
- No product detail page in the storefront.
- No changes to Basket.Api.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] `GET /products/1` returns `200` and the same data as that product in `GET /products`.
- [ ] `GET /products/9999` returns `404`.

## References
