# web 07: List orders

**Status:** Not started

## Goal

Let the shopper find past orders again. Until now, an order page could be reached only right after checkout or with its link.

## Depends on

- web 02: View cart (the `"demo"` constant)
- web 05: View order (the Ordering client and the page that each order links to)
- ordering-api 04: List orders

## Scope

- [ ] The Ordering client can get all orders of the demo user.
- [ ] `/orders` shows the date in UTC and the total of each order, in the order that Ordering.Api returns them: newest first.
- [ ] Each order links to `/orders/{id}`.
- [ ] A shopper without orders sees "No orders yet".
- [ ] Add the Orders menu link. The menu now has the Products, Cart and Orders links.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No paging, sorting options or filters.
- No order lines in the list. They are on the order page.
- No AppHost change. The reference to `ordering-api` already exists.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] The Orders menu link opens `https://localhost:7145/orders`, which shows "No orders yet".
- [ ] Create two orders through Basket.Api, first for product 1 and then for product 2. The commands print two order IDs:

  ```powershell
  foreach ($productId in 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
    (Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/checkout).orderId
  }
  ```

- [ ] Refreshing `/orders` shows exactly two orders: `$39.50` first, then `$89.90`. Each has a date, and the page says it is UTC.
- [ ] The link of the first order opens the page of the second printed ID, with Wireless Mouse. The link of the second order opens the page of the first printed ID, with Mechanical Keyboard.
- [ ] On the dashboard's Traces page, in the newest `webfrontend` trace for `GET /orders`, the only call `webfrontend` makes is one `GET` to `ordering-api`.

## References
