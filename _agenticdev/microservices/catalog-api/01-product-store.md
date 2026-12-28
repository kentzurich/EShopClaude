# catalog-api 01: Product store

**Status:** Not started

## Goal

Give Catalog.Api its own database table for products, so that later specs have somewhere to seed and read them. The table and the AppHost wiring are one spec because the table can't appear in pgAdmin without the connection.

## Depends on

Nothing.

## Scope

- [ ] `Product` entity: `Id` (int), `Name`, `Description`, `Price` (decimal, stored with two decimals).
- [ ] EF Core context, connected to `catalogdb`.
- [ ] `EnsureCreated` at startup.
- [ ] AppHost: `catalog-api` references and waits for `catalogdb`.

## Explicit non-goals

- No seed data (catalog-api 02) and no product endpoints (catalog-api 03 and 04).
- No migrations and no data volume.
- No stock, categories or images.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] pgAdmin shows an empty products table in `catalogdb`, with the four columns and a two-decimal price.
- [ ] After an AppHost restart, `catalog-api` is healthy and the table exists again.

## References
