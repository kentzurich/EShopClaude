# web 07: List orders

**Status:** Done (97e243c5f620868fd06eff95fae07596791ccef4)

**Changed after completion:** each row shows the product names instead of the date, on the branch `feature/web-order-list-names`. This spec describes the page after that change.

## Goal

Let the shopper find past orders again. Until now, an order page could be reached only right after checkout or with its link. Removing the starter's Counter page is part of this spec because the menu must end up with exactly three links, and a page that nothing links to has no use.

## Depends on

- web 02: View cart (the `"demo"` constant)
- web 05: View order (the Ordering client and the page that each order links to)
- ordering-api 04: List orders

## Context

- `EShopClaude.Web` has the Products page at `/`, the Cart page at `/cart` and the Order page at `/orders/{id:guid}`, plus the starter's Counter and Error pages. No page lists orders, and only the redirect after a checkout leads to an order page.
- `OrderingClient` has one method, `GetOrderAsync`. It is already registered in `Program.cs` with the base address `https+http://ordering-api`, and `DemoUser.Id` holds the user ID.
- The `Order` type already has the `Id`, `Lines` and `Total` that this page needs, so this spec adds no response type.
- `OrderDetails.razor` shows money with the format `C`. The default culture is `en-US`. This page uses the same format.
- Ordering.Api returns the orders of one user at `GET /orders?userId={userId}`, newest first and including their lines. A user without orders gets `200` and an empty array.
- `NavMenu.razor` links to Products, Cart and Counter. Removing the Counter page is the last open part of `PLAN.md` step 1.1.
- In the AppHost, `webfrontend` already references and waits for `ordering-api`.

## Scope

- [x] The Ordering client can get all orders of the demo user.
- [x] `/orders` shows the product names and the total of each order, in the order that Ordering.Api returns them: newest first.
- [x] Each order links to `/orders/{id}`. The product names are the link.
- [x] A shopper without orders sees "No orders yet".
- [x] Add the Orders menu link. The menu now has the Products, Cart and Orders links.
- [x] Remove the Counter page and its menu link.

## Response

`GET /orders` returns `200` and an HTML page with the title and heading "Orders". Below the heading is one Bootstrap table with the columns Products and Total and a row per order, in the order Ordering.Api returns them.

| Shown | C# type | Source |
|---|---|---|
| Products | `string` | the `productName` of every line from Ordering.Api, separated by commas, for example `Mechanical Keyboard, Wireless Mouse`; the whole text links to `/orders/{id}` |
| Total | `decimal` | `total` from Ordering.Api, shown as US dollars with two decimals, for example `$89.90` |

| Case | Result |
|---|---|
| The demo user has no orders | `200` with the text "No orders yet", and no table |
| Ordering.Api is unavailable or returns an error | `500`, once the default retries for GET have run out; never "No orders yet" |

- The link uses `id` (`Guid`) from Ordering.Api. The page doesn't show the ID.
- An order has no name of its own, so its product names stand in for one. The page doesn't show the date, which is on the order page. Orders with the same products differ only in their total and their place in the list.
- The names are in the order Ordering.Api returns the lines, which is not guaranteed.
- The page makes one `GET /orders?userId=demo` call per request, and the response waits for it. It uses no streaming rendering.
- Web doesn't sort the orders and doesn't calculate the total.
- The page component is `OrderList.razor`, next to `OrderDetails.razor`.
- The Orders menu link takes the place of the Counter link and keeps its icon, so the CSS doesn't change.
- Web stores nothing, so there is no database schema and no connection string.

## Tasks

1. Add a method to `OrderingClient` that gets the demo user's orders from `/orders?userId={userId}`. An unsuccessful response throws.
2. Add `OrderList.razor` at `/orders`, with the table of orders, or "No orders yet".
3. In `NavMenu.razor`, replace the Counter link with the Orders link.
4. Delete `Counter.razor`.
5. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Web/Components/Pages/OrderList.razor` (new)
- `source/EShopClaude.Web/Components/Pages/Counter.razor` (deleted)
- `source/EShopClaude.Web/Components/Layout/NavMenu.razor`
- `source/EShopClaude.Web/OrderingClient.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`, including its note that the Counter page remains.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No paging, sorting options or filters.
- No dates, quantities or unit prices in the list. They are on the order page.
- No AppHost change. The reference to `ordering-api` already exists.
- No change to `Program.cs`. The interactive server components that only the Counter page used stay registered.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] The Orders menu link opens `https://localhost:7145/orders`, which shows "No orders yet" and no table.
- [x] The menu has exactly three links: Products, Cart and Orders.
- [x] `curl.exe -k -s -o NUL -w "%{http_code}" https://localhost:7145/counter` prints `404`.
- [x] `Get-ChildItem source/EShopClaude.Web/Components -Recurse -File | Select-String counter` prints nothing.
- [x] Create two orders through Basket.Api, first for product 1 and then for product 2. The commands print two order IDs:

  ```powershell
  foreach ($productId in 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
    (Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/checkout).orderId
  }
  ```

- [x] Refreshing `/orders` shows exactly two orders: Wireless Mouse with `$39.50` first, then Mechanical Keyboard with `$89.90`. The page shows no dates.
- [x] The link of the first order opens the page of the second printed ID, with Wireless Mouse. The link of the second order opens the page of the first printed ID, with Mechanical Keyboard.
- [x] On the dashboard's Traces page, in the newest `webfrontend` trace for `GET /orders`, the only call `webfrontend` makes is one `GET` to `ordering-api`.
- [x] A failed call is not "No orders yet". Stop `ordering-api` in the dashboard. `curl.exe -k -s -o NUL -w "%{http_code}" https://localhost:7145/orders` prints `500` once the retries have run out. Start `ordering-api` again: a few seconds after it is healthy, `/orders` shows the same two orders.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (service discovery and failure handling), section 4 (the demo user), section 5 (`GET /orders?userId={userId}` and the order's fields), section 7 (Storefront, the Orders page and the menu), section 9 (left out on purpose), section 10 (removal of the Counter page) and section 11 (US dollar prices).
- [PLAN.md](../../PLAN.md): step 5.4 (List orders) and step 1.1 (the open clean-up of the Counter page).
