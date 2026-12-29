# web 02: View cart

**Status:** Not started

## Goal

Show the shopper what is in the cart and what it costs. The page comes before the **Add to cart** button because that button redirects to it. The Basket client and its AppHost reference are part of this spec because a client without a page that uses it shows nothing.

## Depends on

- basket-api 03: View basket

## Scope

- [ ] AppHost: keep `basket-api` in a variable, and make `webfrontend` reference and wait for it. The variable is the only change outside the `webfrontend` registration.
- [ ] Typed Basket client using service discovery (`https+http://basket-api`), with its own response types.
- [ ] One constant holds the user ID `"demo"`.
- [ ] `/cart` shows the name, unit price and quantity of every line, and the total that Basket.Api returns.
- [ ] An empty cart shows "Your cart is empty".
- [ ] Add the Cart menu link.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No **Add to cart** (web 03), **Remove** (web 04) or **Checkout** (web 06) button.
- No calculation of the total in Web.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [ ] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [ ] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [ ] In the dashboard, the details of `webfrontend` show references to `catalog-api` and `basket-api`, and to no other service.
- [ ] The Cart menu link opens `https://localhost:7145/cart`, which shows "Your cart is empty".
- [ ] Add product 1 twice and product 2 once. The commands print no error:

  ```powershell
  foreach ($productId in 1, 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
  }
  ```

- [ ] Refreshing `/cart` shows Mechanical Keyboard at `$89.90` with quantity 2, Wireless Mouse at `$39.50` with quantity 1, and a total of `$219.30`.
- [ ] On the dashboard's Traces page, in the newest `webfrontend` trace for `GET /cart`, `webfrontend` makes one call, to `basket-api`. The calls to `catalog-api` come from `basket-api`.
- [ ] Stop `catalog-api` in the dashboard. `curl.exe -k -s -o NUL -w "%{http_code}" https://localhost:7145/cart` prints `500` once the retries have run out. Start `catalog-api` again: a few seconds after it is healthy, `/cart` shows the same lines and total.

## References
