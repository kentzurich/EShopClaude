# catalog-api 04: Get product

**Status:** Not started

## Goal

Let callers get one product by its ID. Basket.Api needs this to look up the current name and price of each basket line.

## Depends on

- catalog-api 03: List products

## Context

- Catalog.Api seeds eight products, with IDs 1 to 8, and lists them at `GET /products`. It has no endpoint for a single product yet.
- `GET /products` returns the `Product` entity directly, without a separate response type. This endpoint does the same, so both have the same shape.

## Scope

- [ ] `GET /products/{id}` returns `200` with one product, in the same shape as the list.
- [ ] An unknown ID returns `404`.

## Response

`GET /products/{id}` takes the product ID, an integer, in the path. If the product exists, it returns `200` and one JSON object:

```json
{ "id": 1, "name": "Mechanical Keyboard", "description": "Compact, 75% layout", "price": 89.90 }
```

If no product has that ID, it returns `404` with an empty body. An ID that is not an integer doesn't match the route, so it also gives `404`. An unexpected failure gives the standard `500` problem details.

## Tasks

1. In `Program.cs`, map `GET /products/{id:int}` to a lookup by primary key that returns the product, or `404` if there is none.
2. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Catalog.Api/Program.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No endpoint that gets several products by ID; Basket.Api makes one call per line.
- No product detail page in the storefront.
- No changes to Basket.Api.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] `curl.exe -i http://localhost:5471/products/1` returns `200`, `Content-Type: application/json` and the same data as the product with ID 1 in `curl.exe http://localhost:5471/products`.
- [ ] `curl.exe -i http://localhost:5471/products/9999` returns `404`.
- [ ] `curl.exe -i http://localhost:5471/products/abc` returns `404`.
- [ ] `curl.exe -i http://localhost:5471/products` still returns `200` and all eight products.

## References

- [PROJECT.md](../../PROJECT.md): section 3 (Catalog.Api) and section 9 (left out on purpose).
- [PLAN.md](../../PLAN.md): step 3.1 (Catalog.Api).
