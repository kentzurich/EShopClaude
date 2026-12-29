# web 04: Remove from cart

**Status:** Not started

## Goal

Let the shopper take a product out of the cart. The form post and its redirect are one spec because the check that a refresh doesn't repeat the action needs both.

## Depends on

- web 02: View cart
- basket-api 02: Remove item

## Scope

- [ ] The Basket client can remove a product's whole line.
- [ ] Every line on `/cart` has a **Remove** button, in a form with a unique name (`remove-{productId}`).
- [ ] The form post removes the line for the demo user, then redirects to `/cart`.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No way to lower or set a quantity. **Remove** always takes out the whole line.
- No button that empties the whole cart.
- No AppHost change. The reference to `basket-api` already exists.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] Add product 1 twice and product 2 once. The commands print no error:

  ```powershell
  foreach ($productId in 1, 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
  }
  ```

- [ ] `https://localhost:7145/cart` shows both lines, each with a **Remove** button, and a total of `$219.30`.
- [ ] Pressing **Remove** for Mechanical Keyboard stays on `/cart`, which shows only Wireless Mouse with quantity 1 and a total of `$39.50`.
- [ ] Refreshing `/cart` shows no resubmission warning, and the cart is unchanged.
- [ ] On the dashboard's Traces page, the newest `webfrontend` trace for `POST /cart` contains exactly one `DELETE` to `basket-api`, to `/baskets/demo/items/1`.
- [ ] Pressing **Remove** for Wireless Mouse shows "Your cart is empty".

## References
