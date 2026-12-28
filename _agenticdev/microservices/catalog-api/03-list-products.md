# catalog-api 03: List products

**Status:** Not started

## Goal

Let callers get the whole catalog in one call, which the storefront's Products page needs.

## Depends on

- catalog-api 02: Seed products

## Scope

- [ ] `GET /products` returns `200` with an array of products, ordered by ID.
- [ ] Each product has `id`, `name`, `description` and `price`.

## Explicit non-goals

- No `GET /products/{id}` (catalog-api 04).
- No search, filtering, sorting options or paging.
- No output caching.
- No storefront page.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] `GET /products` returns `200` and every seeded product, in ID order.
- [ ] The names, descriptions and prices match the rows in pgAdmin.

## References
