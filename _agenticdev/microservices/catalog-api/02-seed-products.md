# catalog-api 02: Seed products

**Status:** Not started

## Goal

Fill the catalog at startup, so that every run of the demo begins with the same products to sell.

## Depends on

- catalog-api 01: Product store

## Context

- Catalog.Api creates the `Products` table with `EnsureCreated` in `Program.cs`, before the app accepts requests. The table is empty.
- The database generates the IDs, starting at 1. The PostgreSQL container has no data volume, so every AppHost run starts with a new database and the IDs start at 1 again.
- Restarting only `catalog-api` keeps the database. The empty-table check is what prevents duplicates then.

## Scope

- [ ] About eight products with a name, description and US dollar price.
- [ ] Add them at startup, only if the table is empty.

## Seed data

The products are added in this order, without setting an ID.

| Id | Name | Description | Price |
|---|---|---|---|
| 1 | Mechanical Keyboard | Compact, 75% layout | 89.90 |
| 2 | Wireless Mouse | Ergonomic, with silent clicks | 39.50 |
| 3 | 27-inch Monitor | 4K IPS panel with USB-C | 279.00 |
| 4 | USB-C Hub | Seven ports, including HDMI and Ethernet | 45.00 |
| 5 | Noise-Cancelling Headphones | Over-ear, 30-hour battery | 199.99 |
| 6 | HD Webcam | 1080p with a privacy shutter | 64.90 |
| 7 | Laptop Stand | Adjustable aluminium stand | 34.95 |
| 8 | Desk Lamp | Dimmable LED with a warm light mode | 49.00 |

If seeding fails, the service stops with an error, as it does when `EnsureCreated` fails.

## Tasks

1. Add `ProductSeed` with the eight products.
2. In `Program.cs`, after `EnsureCreated`, add them if the table is empty.
3. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Catalog.Api/ProductSeed.cs` (new)
- `source/EShopClaude.Catalog.Api/Program.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No product endpoints (catalog-api 03 and 04).
- No creating, editing or deleting products through the API.
- No seed files or configuration; the products are defined in code.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the SQL in pgAdmin's Query Tool, connected to `catalogdb`.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] `curl.exe -i http://localhost:5471/health` returns `200` and `Healthy`.
- [ ] `SELECT "Id", "Name", "Description", "Price" FROM "Products" ORDER BY "Id";` returns exactly the eight rows of the seed data, with IDs 1 to 8 and two-decimal prices.
- [ ] After restarting only `catalog-api` from the dashboard, `SELECT count(*) FROM "Products";` still returns `8`.
- [ ] After stopping the AppHost with Ctrl+C and running it again, the same query returns the same eight rows with the same IDs.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (no data volumes), section 3 (Catalog.Api), section 9 (left out on purpose) and section 11 (assumptions about IDs, prices and the seeded products).
- [PLAN.md](../../PLAN.md): step 3.1 (Catalog.Api).
