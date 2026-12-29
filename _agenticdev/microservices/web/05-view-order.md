# web 05: View order

**Status:** Not started

## Goal

Show the shopper one order as it was charged. The page comes before the **Checkout** button because that button redirects to it. The Ordering client and its AppHost reference are part of this spec because a client without a page that uses it shows nothing.

## Depends on

- web 01: List products (the page that the link goes back to)
- ordering-api 03: Get order

## Scope

- [ ] AppHost: `webfrontend` references and waits for `ordering-api`.
- [ ] Typed Ordering client using service discovery (`https+http://ordering-api`), with its own response types.
- [ ] `/orders/{id}` shows the order ID, the date in UTC, every line (name, unit price and quantity) and the total that Ordering.Api returns.
- [ ] An unknown ID shows "Order not found".
- [ ] The page links back to the products.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No **Checkout** button (web 06).
- No list of orders and no Orders menu link (web 07).
- No calculation of the total in Web.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] In the dashboard, the details of `webfrontend` show references to `catalog-api`, `basket-api` and `ordering-api`.
- [ ] Create an order through Basket.Api. The last line prints a URL that ends in a GUID:

  ```powershell
  foreach ($productId in 1, 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
  }
  $orderId = (Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/checkout).orderId
  "https://localhost:7145/orders/$orderId"
  ```

- [ ] Opening that URL shows the same ID, Mechanical Keyboard at `$89.90` with quantity 2, Wireless Mouse at `$39.50` with quantity 1, and a total of `$219.30`. The date is the `createdAt` from `curl.exe "http://localhost:5473/orders/$orderId"`, and the page says it is UTC.
- [ ] The page shows what was charged. In pgAdmin's Query Tool, connected to `catalogdb`, run `UPDATE "Products" SET "Price" = 99.90 WHERE "Id" = 1;`. After a refresh, the order still shows `$89.90` and `$219.30`.
- [ ] On the dashboard's Traces page, in the newest `webfrontend` trace for that page, the only call `webfrontend` makes is one `GET` to `ordering-api`. The trace doesn't include `catalog-api`.
- [ ] The link on the page opens the Products page at `/`.
- [ ] `https://localhost:7145/orders/00000000-0000-0000-0000-000000000000` shows "Order not found".

## References
