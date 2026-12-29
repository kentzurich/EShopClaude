# web 05: View order

**Status:** Done (97a0c903fb1e2bfff449dc2d56fdf414eca19eaa)

## Goal

Show the shopper one order as it was charged. The page comes before the **Checkout** button because that button redirects to it. The Ordering client and its AppHost reference are part of this spec because a client without a page that uses it shows nothing.

## Depends on

- web 01: List products (the page that the link goes back to)
- ordering-api 03: Get order

## Context

- `EShopClaude.Web` has the Products page at `/` and the Cart page at `/cart`, plus the starter's Counter and Error pages. No page shows an order.
- `Program.cs` registers two typed HTTP clients, `CatalogClient` and `BasketClient`, each with a service discovery base address. It also sets the default culture to `en-US`, so the currency format `C` shows US dollars and the date format `g` shows `12/28/2026 10:15 AM`.
- `Cart.razor` already shows lines and a total in one Bootstrap table with the columns Name, Unit price and Quantity. The order page follows it, without the **Remove** column.
- Ordering.Api returns one order at `GET /orders/{id}`, with `id`, `userId`, `createdAt`, `total` and `lines` (`productId`, `productName`, `unitPrice`, `quantity`). An unknown ID gives `404` with an empty body. The order of the lines is not guaranteed.
- In the AppHost, `ordering-api` is already kept in the variable `orderingApi`, but `webfrontend` references and waits for `catalog-api` and `basket-api` only.
- Web finds Ordering.Api through the AppHost reference, under the name `ordering-api`. No address goes in `appsettings`. `AddServiceDefaults()` already turns on service discovery and resilience for every HTTP client, so this spec adds no package.

## Scope

- [x] AppHost: `webfrontend` references and waits for `ordering-api`.
- [x] Typed Ordering client using service discovery (`https+http://ordering-api`), with its own response types.
- [x] `/orders/{id}` shows the order ID, the date in UTC, every line (name, unit price and quantity) and the total that Ordering.Api returns.
- [x] An unknown ID shows "Order not found", with status `404`.
- [x] The page links back to the products with a **Continue shopping** link, also when the order is not found.

## Response

`GET /orders/{id}` takes the order ID, a GUID, in the path. It returns `200` and an HTML page with the title and heading "Order". The order ID and the date come first, then one Bootstrap table with a row per line, in the order Ordering.Api returns them, and the total below the rows. The **Continue shopping** link to `/` comes last.

| Shown | C# type | Source |
|---|---|---|
| Order ID | `Guid` | `id` from Ordering.Api |
| Date | `DateTime` | `createdAt` from Ordering.Api, in the `en-US` short format to the minute, followed by `UTC`, for example `12/28/2026 10:15 AM UTC` |
| Name | `string` | `productName` from Ordering.Api |
| Unit price | `decimal` | `unitPrice` from Ordering.Api, shown as US dollars with two decimals, for example `$89.90` |
| Quantity | `int` | `quantity` from Ordering.Api |
| Total | `decimal` | `total` from Ordering.Api, in the same currency format |

| Case | Result |
|---|---|
| No order has that ID | `404` with the text "Order not found" and the **Continue shopping** link, and no ID, date, table or total |
| The ID is not a GUID, for example `/orders/abc` | `404` with an empty body, because the route doesn't match; the browser shows its own error page |
| Ordering.Api is unavailable or returns any other error | `500`, once the default retries for GET have run out; never "Order not found" |

- Web reads the order into its own types: `Order`, with `Id`, `CreatedAt`, `Total` and `Lines`, and `OrderLine`, with `ProductName`, `UnitPrice` and `Quantity`. It doesn't read `userId` or `productId`, because the page shows neither.
- The page component is `OrderDetails.razor`, not `Order.razor`, because a component named `Order` would hide the `Order` type inside its own page.
- The page makes one `GET /orders/{id}` call per request, and the response waits for it. It uses no streaming rendering, which would send `200` before the call has finished.
- The page doesn't check that the order belongs to the demo user. An order is found by its link only.
- Web stores nothing, so there is no database schema and no connection string.

## Tasks

1. In the AppHost, make `webfrontend` reference and wait for `ordering-api`.
2. Add `Order` and `OrderLine`, and `OrderingClient`, a typed HTTP client with one method that gets an order from `/orders/{id}`. A `404` returns no order; any other unsuccessful response throws.
3. In `Program.cs`, register `OrderingClient` with the base address `https+http://ordering-api`.
4. Add `OrderDetails.razor` at `/orders/{id:guid}`, with the ID, date, lines and total, or "Order not found" with status `404`. Both cases end with the **Continue shopping** link.
5. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Web/Order.cs` (new)
- `source/EShopClaude.Web/OrderLine.cs` (new)
- `source/EShopClaude.Web/OrderingClient.cs` (new)
- `source/EShopClaude.Web/Components/Pages/OrderDetails.razor` (new)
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
- No **Checkout** button (web 06).
- No list of orders and no Orders menu link (web 07).
- No calculation of the total in Web.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run` and in the same PowerShell window, because later checks use `$orderId`.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] In the dashboard, the details of `webfrontend` show references to `catalog-api`, `basket-api` and `ordering-api`.
- [x] Create an order through Basket.Api. The last line prints a URL that ends in a GUID:

  ```powershell
  foreach ($productId in 1, 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
  }
  $orderId = (Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/checkout).orderId
  "https://localhost:7145/orders/$orderId"
  ```

- [x] Opening that URL shows the same ID, Mechanical Keyboard at `$89.90` with quantity 2, Wireless Mouse at `$39.50` with quantity 1, and a total of `$219.30`. The date is the `createdAt` from `curl.exe "http://localhost:5473/orders/$orderId"`, to the minute and in the form `12/28/2026 10:15 AM UTC`.
- [x] The page shows what was charged. In pgAdmin's Query Tool, connected to `catalogdb`, run `UPDATE "Products" SET "Price" = 99.90 WHERE "Id" = 1;`. After a refresh, the order still shows `$89.90` and `$219.30`.
- [x] On the dashboard's Traces page, in the newest `webfrontend` trace for that page, the only call `webfrontend` makes is one `GET` to `ordering-api`. The trace doesn't include `catalog-api`.
- [x] The **Continue shopping** link on the page opens the Products page at `/`.
- [x] `https://localhost:7145/orders/00000000-0000-0000-0000-000000000000` shows "Order not found", and its **Continue shopping** link opens the Products page.
- [x] `curl.exe -k -s -o NUL -w "%{http_code}" https://localhost:7145/orders/00000000-0000-0000-0000-000000000000` prints `404`.
- [x] `curl.exe -k -s -o NUL -w "%{http_code}" https://localhost:7145/orders/abc` prints `404`.
- [x] A failed call is not "Order not found". Stop `ordering-api` in the dashboard. `curl.exe -k -s -o NUL -w "%{http_code}" "https://localhost:7145/orders/$orderId"` prints `500` once the retries have run out. Start `ordering-api` again: a few seconds after it is healthy, the order page shows the same order.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (service discovery, separate types per service and failure handling), section 5 (`GET /orders/{id}` and the order's fields), section 7 (Storefront, the order page), section 9 (left out on purpose) and section 11 (order IDs, US dollar prices and UTC dates).
- [PLAN.md](../../PLAN.md): step 5.3 (Check out and see the order).
