# web 06: Checkout

**Status:** Done (c86e3322194b007052ae199f495d38a24ba3261d)

## Goal

Let the shopper turn the cart into an order with one button and land on that order. The form post and its redirect are one spec because the check that a refresh doesn't create a second order needs both. Hiding the button on an empty cart is included because it is a condition on that same button.

## Depends on

- web 02: View cart
- web 05: View order
- basket-api 04: Checkout

## Context

- `Cart.razor` at `/cart` shows the demo user's basket in one table, with a **Remove** form per line and the total in the table's footer. An empty basket shows only "Your cart is empty". Nothing on the page starts a checkout.
- The page already has the form post pattern from web 03 and web 04: a form with a `@formname`, an `<AntiforgeryToken />` and an `@onsubmit` handler that calls the client and then redirects. This spec follows it.
- `BasketClient` has `GetBasketAsync`, `AddItemAsync` and `RemoveItemAsync`. It is already registered in `Program.cs`, and `DemoUser.Id` holds the user ID.
- Basket.Api checks out at `POST /baskets/{userId}/checkout`, without a request body. It returns `200` with `{ "orderId": "..." }`, or `400` if the basket is empty. It reads current prices from Catalog.Api, creates the order in Ordering.Api and only then deletes the basket.
- `OrderDetails.razor` at `/orders/{id:guid}` shows one order. No page links to it yet.
- `ServiceDefaults` already turns off retries for POST, because it is an unsafe method.

## Scope

- [x] The Basket client can check out and returns the order ID. It sends no request body.
- [x] `/cart` has a **Checkout** button, which is hidden when the cart is empty.
- [x] The form post checks out for the demo user, then redirects to `/orders/{id}`.

## Response

`GET /cart` returns the same page as before, with one form below the table. The form holds only a **Checkout** button, styled with the Bootstrap classes `btn btn-primary`. An empty cart still shows only "Your cart is empty".

The form posts to `/cart` and is named `checkout`. It has no fields.

| Case | Result of `POST /cart` |
|---|---|
| The order is created | a redirect to `/orders/{id}`, with the order ID from Basket.Api |
| The cart is already empty, on an outdated cart page (Back button or old browser tab) | `400`; no order is created |
| Ordering.Api is unavailable or returns an error | `500`, without a redirect; the cart is unchanged |
| Basket.Api is unavailable or returns an error | `500`, without a redirect; Web never retries the checkout `POST` |
| Catalog.Api is unavailable | `500`, once the default retries for GET have run out; no order is created and the cart is unchanged |

| Class in Web | Field | C# type | Source |
|---|---|---|---|
| `CheckoutResponse` | `OrderId` | `Guid` | `orderId` from Basket.Api |

- The Basket client sends `POST /baskets/demo/checkout`, without a body.
- To find the submitted form, Blazor renders the cart again. Each press therefore makes one `GET /baskets/demo` call before the checkout `POST`.
- The `400` is a known limit that we accept, as in web 04. The button is hidden on an empty cart, so Blazor can't find its form. Opening `/cart` again shows the correct cart, and no code handles this case.
- The shopper pays the price at the moment of checkout, even if the open cart page shows an older one. The order page shows what was charged.
- The form is an ordinary browser post, without Blazor's enhanced form handling.
- Web stores nothing, so there is no database schema and no connection string.

## Tasks

1. Add `CheckoutResponse`.
2. Add a method to `BasketClient` that sends `POST` to `/baskets/{userId}/checkout` for the demo user, without a body, and returns the order ID. An unsuccessful response throws.
3. In `Cart.razor`, add the `checkout` form below the table, inside the branch for a cart with items: an antiforgery token and the **Checkout** button.
4. In `Cart.razor`, handle the form post: check out, then redirect to `/orders/{id}`.
5. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Web/CheckoutResponse.cs` (new)
- `source/EShopClaude.Web/BasketClient.cs`
- `source/EShopClaude.Web/Components/Pages/Cart.razor`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No protection against a double click. Two orders from two simultaneous checkouts is an accepted limit (`PROJECT.md` section 9).
- No special handling of a checkout from an outdated cart page.
- No confirmation page, payment or address.
- No AppHost change. The references to `basket-api` and `ordering-api` already exist.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] `https://localhost:7145/cart` shows "Your cart is empty" and no **Checkout** button.
- [x] Add product 1 twice and product 2 once. The commands print no error:

  ```powershell
  foreach ($productId in 1, 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
  }
  ```

- [x] Refreshing `/cart` shows a total of `$219.30` and the **Checkout** button. Leave this page open.
- [x] The shopper pays the price at checkout. In pgAdmin's Query Tool, connected to `catalogdb`, run `UPDATE "Products" SET "Price" = 99.90 WHERE "Id" = 1;`. Then press **Checkout** without refreshing. The browser lands on `/orders/{id}`, which shows Mechanical Keyboard at `$99.90` with quantity 2, Wireless Mouse at `$39.50` with quantity 1, and a total of `$239.30`.
- [x] Refreshing the order page shows no resubmission warning, and `(Invoke-RestMethod "http://localhost:5473/orders?userId=demo").Count` prints `1`.
- [x] `/cart` shows "Your cart is empty" and no **Checkout** button.
- [x] On the dashboard's Traces page, in the newest `webfrontend` trace for `POST /cart`, `webfrontend` makes one call, `GET /baskets/demo` to `basket-api`. Blazor records the button's handler as a separate trace: in the newest `Event onsubmit` trace, the only call `webfrontend` makes is one `POST` to `basket-api`, to `/baskets/demo/checkout`. The `POST` to `ordering-api` comes from `basket-api`.
- [x] A failed checkout keeps the cart. Add products again with the command above, stop `ordering-api` in the dashboard, open `/cart` and press **Checkout**. The browser shows an error, its developer tools (Network tab) show status `500` for the `POST` to `/cart`, and opening `/cart` again still shows both lines. Start `ordering-api` again: a few seconds after it is healthy, **Checkout** lands on the new order.
- [x] An outdated cart page can't create an order. Add products again with the command above, and open `/cart` in two browser tabs. In the first tab, **Checkout** lands on the new order. In the second tab, pressing **Checkout** gives status `400` for the `POST` to `/cart` in the developer tools (Network tab). Opening `/cart` again shows "Your cart is empty", and `(Invoke-RestMethod "http://localhost:5473/orders?userId=demo").Count` prints `3`.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (no retries for unsafe methods, and failure handling), section 4 (`POST /baskets/{userId}/checkout` and the demo user), section 6 (checkout flow), section 7 (Storefront: form posts, redirects and the hidden **Checkout** button), section 9 (left out on purpose, including the accepted limit on duplicate orders) and section 11 (order IDs).
- [PLAN.md](../../PLAN.md): step 5.3 (Check out and see the order).
