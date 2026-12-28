# ordering-api 01: Order store

**Status:** Not started

## Goal

Give Ordering.Api its own database tables for orders and their lines, so that later specs can save and read them. The tables and the AppHost wiring are one spec because the tables can't appear in pgAdmin without the connection.

## Depends on

Nothing.

## Scope

- [ ] Order entity: `Id` (GUID), `UserId`, `CreatedAt` (UTC), `Total` (decimal, two decimals), `Lines`.
- [ ] Order line entity: `ProductId`, `ProductName`, `UnitPrice` (decimal, two decimals), `Quantity`.
- [ ] EF Core context, connected to `orderingdb`.
- [ ] `EnsureCreated` at startup.
- [ ] AppHost: `ordering-api` references and waits for `orderingdb`.

## Explicit non-goals

- No order endpoints (ordering-api 02 and 03).
- No migrations, data volume or seeded orders.
- No order status or shipping details.
- No reference to Catalog.Api or its database.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] pgAdmin shows empty order and order line tables in `orderingdb`, linked by a foreign key.
- [ ] After an AppHost restart, `ordering-api` is healthy and the tables exist again.

## References
