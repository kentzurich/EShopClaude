# catalog-api 03: List products

**Status:** Not started

## Goal

Let callers get the whole catalog in one call, which the storefront's Products page needs.

## Depends on

- catalog-api 02: Seed products

## Context

- Catalog.Api creates the `Products` table and seeds eight products, with IDs 1 to 8, before the app accepts requests. It has no product endpoints yet.
- The `Product` entity has exactly the four fields of the response. The endpoint returns it directly, without a separate response type.

## Scope

- [ ] `GET /products` returns `200` with an array of products, ordered by ID.
- [ ] Each product has `id`, `name`, `description` and `price`.

## Response

`GET /products` takes no parameters. It returns `200` and a JSON array, with each product in this shape:

```json
{ "id": 1, "name": "Mechanical Keyboard", "description": "Compact, 75% layout", "price": 89.90 }
```

An empty table gives an empty array. There are no error responses of its own; an unexpected failure gives the standard `500` problem details.

## Tasks

1. In `Program.cs`, map `GET /products` to a query that returns all products ordered by ID.
2. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Catalog.Api/Program.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No `GET /products/{id}` (catalog-api 04).
- No search, filtering, sorting options or paging.
- No output caching.
- No storefront page.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the SQL in pgAdmin's Query Tool, connected to `catalogdb`.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] `curl.exe -i http://localhost:5471/products` returns `200`, `Content-Type: application/json` and an array of eight products, with IDs 1 to 8 in that order.
- [ ] Each product in the response has exactly the fields `id`, `name`, `description` and `price`, and prices have two decimals, for example `89.90`.
- [ ] The names, descriptions and prices match the rows of `SELECT "Id", "Name", "Description", "Price" FROM "Products" ORDER BY "Id";`.

## References

- [PROJECT.md](../../PROJECT.md): section 3 (Catalog.Api) and section 9 (left out on purpose).
- [PLAN.md](../../PLAN.md): step 3.1 (Catalog.Api).
