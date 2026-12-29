# web 03: Add to cart

**Status:** Not started

## Goal

Let the shopper put a product in the cart from the Products page. The form post and its redirect to the cart are one spec because the check that a refresh doesn't add the product again needs both.

## Depends on

- web 01: List products
- web 02: View cart
- basket-api 01: Add item

## Scope

- [ ] The Basket client can add a product. It sends only the product ID.
- [ ] Every product on `/` has an **Add to cart** button, in a form with a unique name (`add-{productId}`).
- [ ] The form post adds the product for the demo user, then redirects to `/cart`.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No quantity field and no cart badge.
- No AppHost change. The references to `catalog-api` and `basket-api` already exist.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] On `https://localhost:7145/`, each of the eight products has an **Add to cart** button.
- [ ] Pressing it for Wireless Mouse opens `/cart`, which shows one line: Wireless Mouse at `$39.50`, quantity 1, total `$39.50`. This proves that each button adds its own product.
- [ ] Going back to `/` and pressing it for Wireless Mouse again shows quantity 2 and a total of `$79.00`, still on one line.
- [ ] Refreshing `/cart` twice shows no resubmission warning, and the quantity stays 2.
- [ ] On the dashboard's Traces page, the newest `webfrontend` trace for `POST /` contains exactly one `POST` to `basket-api`, to `/baskets/demo/items`.

## References
