# web 01: List products

**Status:** Done (1763673cdf176e9fbbd9e3d35656afaae943c70c)

## Goal

Show the shopper every product with its description and price on the home page. The Catalog client and its AppHost reference are part of this spec because a client without a page that uses it shows nothing.

## Depends on

- catalog-api 03: List products

## Context

- `EShopClaude.Web` is what remains of the Blazor starter: a Home page at `/` with a welcome text, a Counter page and an Error page. The menu links to Home and Counter. It calls no service and has no HTTP client.
- Catalog.Api returns every product at `GET /products`, ordered by ID, with `id`, `name`, `description` and `price`. It seeds eight products, with IDs 1 to 8.
- In the AppHost, `webfrontend` has external endpoints and a health check, but no references. The `catalogApi` variable already exists, because `basket-api` uses it.
- Web finds Catalog.Api through the AppHost reference, under the name `catalog-api`. No address goes in `appsettings`. `AddServiceDefaults()` already turns on service discovery and resilience for every HTTP client, so this spec adds no package.
- `Program.cs` turns on interactive server components, which only the Counter page uses. Leave that as it is.

## Scope

- [x] AppHost: `webfrontend` references and waits for `catalog-api`.
- [x] Typed Catalog client using service discovery (`https+http://catalog-api`), with its own response type.
- [x] `/` becomes the Products page and shows the name, description and US dollar price of every product.
- [x] The Home menu link becomes Products.

## Response

`GET /` takes no parameters. It returns `200` and an HTML page with the title and heading "Products", and one Bootstrap table with a row per product, in the order Catalog.Api returns them:

| Column | C# type | Source |
|---|---|---|
| Name | `string` | `name` from Catalog.Api |
| Description | `string` | `description` from Catalog.Api |
| Price | `decimal` | `price` from Catalog.Api, shown as US dollars with two decimals, for example `$89.90` |

- From Catalog.Api, Web reads only these three fields, into its own `CatalogProduct` type. It doesn't read `id`; web 03 adds it.
- The default culture is set to `en-US` once at startup, so the currency format `C` gives the same result on every machine and on every later page.
- The page makes one `GET /products` call per request, and the response waits for it. It uses no streaming rendering, which would send `200` before the call has finished.
- If the call fails, the page fails with `500` once the default retries for GET have run out. It shows no empty, partial or cached list.
- Web stores nothing, so there is no database schema and no connection string.

## Tasks

1. In the AppHost, make `webfrontend` reference and wait for `catalogApi`.
2. Add `CatalogProduct`, with `Name`, `Description` and `Price`, and `CatalogClient`, a typed HTTP client with one method that gets all products from `/products`. An unsuccessful response throws.
3. In `Program.cs`, register `CatalogClient` with the base address `https+http://catalog-api`, and set the default culture to `en-US`.
4. Rename `Home.razor` to `Products.razor`, still at `/`, and replace its content with the products table.
5. In `NavMenu.razor`, change the text of the Home link to Products.
6. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Web/CatalogProduct.cs` (new)
- `source/EShopClaude.Web/CatalogClient.cs` (new)
- `source/EShopClaude.Web/Components/Pages/Products.razor` (new, renamed from `Home.razor`)
- `source/EShopClaude.Web/Components/Pages/Home.razor` (removed)
- `source/EShopClaude.Web/Components/Layout/NavMenu.razor`
- `source/EShopClaude.Web/Program.cs`
- `source/EShopClaude.AppHost/AppHost.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No **Add to cart** button (web 03).
- No removal of the Counter page. That is the open part of `PLAN.md` step 1.1, on its own branch.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] In the dashboard, the details of `webfrontend` show a reference to `catalog-api` and to no other service.
- [x] `https://localhost:7145/` shows eight products in the same order as `curl.exe http://localhost:5471/products`, with the same names, descriptions and prices. The first is Mechanical Keyboard, "Compact, 75% layout", `$89.90`.
- [x] The menu shows Products instead of Home, and the link opens `/`.
- [x] On the dashboard's Traces page, the newest `webfrontend` trace for `GET /` contains one call to `catalog-api`, to `/products`.
- [x] Stop `catalog-api` in the dashboard. `curl.exe -k -s -o NUL -w "%{http_code}" https://localhost:7145/` prints `500` once the retries have run out, and the browser shows an error on `/`, not an empty or partial list. Start `catalog-api` again: a few seconds after it is healthy, `/` shows the eight products.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (service discovery, separate types per service and failure handling), section 3 (`GET /products`), section 7 (Storefront), section 9 (left out on purpose) and section 11 (US dollar prices).
- [PLAN.md](../../PLAN.md): step 5.1 (List products) and step 1.1 (the open clean-up of the Counter page).
