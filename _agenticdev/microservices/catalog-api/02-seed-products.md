# catalog-api 02: Seed products

**Status:** Not started

## Goal

Fill the catalog at startup, so that every run of the demo begins with the same products to sell.

## Depends on

- catalog-api 01: Product store

## Scope

- [ ] About eight products with a name, description and US dollar price.
- [ ] Add them at startup, only if the table is empty.

## Explicit non-goals

- No product endpoints (catalog-api 03 and 04).
- No creating, editing or deleting products through the API.
- No seed files or configuration; the products are defined in code.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] pgAdmin shows about eight products in `catalogdb`, with two-decimal prices.
- [ ] Restarting only `catalog-api` from the dashboard adds no duplicates.
- [ ] An AppHost restart gives the same products with the same IDs.

## References
