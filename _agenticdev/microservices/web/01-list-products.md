# web 01: List products

**Status:** Not started

## Goal

Show the shopper every product with its description and price on the home page. The Catalog client and its AppHost reference are part of this spec because a client without a page that uses it shows nothing.

## Depends on

- catalog-api 03: List products

## Scope

- [ ] AppHost: `webfrontend` references and waits for `catalog-api`.
- [ ] Typed Catalog client using service discovery (`https+http://catalog-api`), with its own response type.
- [ ] `/` becomes the Products page and shows the name, description and US dollar price of every product.
- [ ] The Home menu link becomes Products.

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

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] In the dashboard, the details of `webfrontend` show a reference to `catalog-api` and to no other service.
- [ ] `https://localhost:7145/` shows eight products in the same order as `curl.exe http://localhost:5471/products`, with the same names, descriptions and prices. The first is Mechanical Keyboard, "Compact, 75% layout", `$89.90`.
- [ ] The menu shows Products instead of Home, and the link opens `/`.
- [ ] On the dashboard's Traces page, the newest `webfrontend` trace for `GET /` contains one call to `catalog-api`, to `/products`.
- [ ] Stop `catalog-api` in the dashboard. `curl.exe -k -s -o NUL -w "%{http_code}" https://localhost:7145/` prints `500` once the retries have run out, and the browser shows an error on `/`, not an empty or partial list. Start `catalog-api` again: a few seconds after it is healthy, `/` shows the eight products.

## References
