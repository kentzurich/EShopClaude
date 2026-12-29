# web 06: Checkout

**Status:** Not started

## Goal

Let the shopper turn the cart into an order with one button and land on that order. The form post and its redirect are one spec because the check that a refresh doesn't create a second order needs both. Hiding the button on an empty cart is included because it is a condition on that same button.

## Depends on

- web 02: View cart
- web 05: View order
- basket-api 04: Checkout

## Scope

- [ ] The Basket client can check out and returns the order ID. It sends no request body.
- [ ] `/cart` has a **Checkout** button, which is hidden when the cart is empty.
- [ ] The form post checks out for the demo user, then redirects to `/orders/{id}`.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No protection against a double click. Two orders from two simultaneous checkouts is an accepted limit (`PROJECT.md` section 9).
- No confirmation page, payment or address.
- No AppHost change. The references to `basket-api` and `ordering-api` already exist.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] `https://localhost:7145/cart` shows "Your cart is empty" and no **Checkout** button.
- [ ] Add product 1 twice and product 2 once. The commands print no error:

  ```powershell
  foreach ($productId in 1, 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
  }
  ```

- [ ] Refreshing `/cart` shows a total of `$219.30` and the **Checkout** button. Leave this page open.
- [ ] The shopper pays the price at checkout. In pgAdmin's Query Tool, connected to `catalogdb`, run `UPDATE "Products" SET "Price" = 99.90 WHERE "Id" = 1;`. Then press **Checkout** without refreshing. The browser lands on `/orders/{id}`, which shows Mechanical Keyboard at `$99.90` with quantity 2, Wireless Mouse at `$39.50` with quantity 1, and a total of `$239.30`.
- [ ] Refreshing the order page shows no resubmission warning, and `(Invoke-RestMethod "http://localhost:5473/orders?userId=demo").Count` prints `1`.
- [ ] `/cart` shows "Your cart is empty" and no **Checkout** button.
- [ ] On the dashboard's Traces page, in the `webfrontend` trace for `POST /cart`, the only `POST` that `webfrontend` makes goes to `basket-api`, to `/baskets/demo/checkout`. The `POST` to `ordering-api` comes from `basket-api`.
- [ ] A failed checkout keeps the cart. Add products again with the command above, stop `ordering-api` in the dashboard, open `/cart` and press **Checkout**. The browser shows an error, its developer tools (Network tab) show status `500` for the `POST` to `/cart`, and opening `/cart` again still shows both lines. Start `ordering-api` again: a few seconds after it is healthy, **Checkout** lands on the new order.

## References
