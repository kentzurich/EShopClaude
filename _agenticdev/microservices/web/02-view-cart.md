# web 02: View cart

**Status:** Done (3d0383a48fb2c54203bde846ceb0c53c3ab7ea50)

## Goal

Show the shopper what is in the cart and what it costs. The page comes before the **Add to cart** button because that button redirects to it. The Basket client and its AppHost reference are part of this spec because a client without a page that uses it shows nothing.

## Depends on

- web 01: List products
- basket-api 03: View basket

## Context

- `EShopClaude.Web` has the Products page at `/`, a Counter page and an Error page. The menu links to Products and Counter. Its only HTTP client is `CatalogClient`, registered in `Program.cs` with the base address `https+http://catalog-api`.
- `Program.cs` already sets the default culture to `en-US`, so the currency format `C` shows US dollars on every page.
- Basket.Api returns a user's basket at `GET /baskets/{userId}`, with `items` (`productId`, `productName`, `unitPrice`, `quantity`) and `total`. It gets the names and prices from Catalog.Api on every view. An unknown user gets `200` with no items and total 0. If Catalog.Api is unavailable, it returns `500` once its own retries have run out.
- In the AppHost, `webfrontend` references and waits for `catalog-api` only. The `basket-api` resource isn't kept in a variable yet.
- Web finds Basket.Api through the AppHost reference, under the name `basket-api`. No address goes in `appsettings`. `AddServiceDefaults()` already turns on service discovery and resilience for every HTTP client, so this spec adds no package.
- Nothing in Web holds the user ID yet. The Ordering client will need it too, in web 07.

## Scope

- [x] AppHost: keep `basket-api` in a variable, and make `webfrontend` reference and wait for it. The variable is the only change outside the `webfrontend` registration.
- [x] Typed Basket client using service discovery (`https+http://basket-api`), with its own response types.
- [x] One constant holds the user ID `"demo"`.
- [x] `/cart` shows the name, unit price and quantity of every line, and the total that Basket.Api returns.
- [x] An empty cart shows "Your cart is empty".
- [x] Add the Cart menu link.

## Response

`GET /cart` takes no parameters. It returns `200` and an HTML page with the title and heading "Cart". A cart with lines is one Bootstrap table with a row per line, in the order Basket.Api returns them, and the total below the rows:

| Shown | C# type | Source |
|---|---|---|
| Name | `string` | `productName` from Basket.Api |
| Unit price | `decimal` | `unitPrice` from Basket.Api, shown as US dollars with two decimals, for example `$89.90` |
| Quantity | `int` | `quantity` from Basket.Api |
| Total | `decimal` | `total` from Basket.Api, in the same currency format |

| Case | Result |
|---|---|
| The basket has no items | `200` with the text "Your cart is empty", and no table or total |
| Basket.Api is unavailable or returns an error | `500`, once the default retries for GET have run out; no empty, partial or cached cart |

- Web reads the basket into its own types: `Basket`, with `Items` and `Total`, and `BasketItem`, with `ProductName`, `UnitPrice` and `Quantity`. It doesn't read `productId`; web 04 adds it.
- The user ID `"demo"` is the constant `Id` in its own static class, `DemoUser`. The Basket client uses it now, and the Ordering client will in web 07.
- The page makes one `GET /baskets/demo` call per request, and the response waits for it. It uses no streaming rendering, which would send `200` before the call has finished.
- Web stores nothing, so there is no database schema and no connection string.

## Tasks

1. In the AppHost, keep `basket-api` in a variable, and make `webfrontend` reference and wait for it.
2. Add `DemoUser`, a static class with the constant `Id`, set to `"demo"`.
3. Add `Basket` and `BasketItem`, and `BasketClient`, a typed HTTP client with one method that gets the demo user's basket from `/baskets/{userId}`. An unsuccessful response throws.
4. In `Program.cs`, register `BasketClient` with the base address `https+http://basket-api`.
5. Add `Cart.razor` at `/cart`, with the lines and the total, or "Your cart is empty".
6. In `NavMenu.razor`, add the Cart link directly after Products. Use the icon class `bi-list-nested`, which `NavMenu.razor.css` already defines.
7. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Web/DemoUser.cs` (new)
- `source/EShopClaude.Web/Basket.cs` (new)
- `source/EShopClaude.Web/BasketItem.cs` (new)
- `source/EShopClaude.Web/BasketClient.cs` (new)
- `source/EShopClaude.Web/Components/Pages/Cart.razor` (new)
- `source/EShopClaude.Web/Components/Layout/NavMenu.razor`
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
- No **Add to cart** (web 03), **Remove** (web 04) or **Checkout** (web 06) button.
- No calculation of the total in Web.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] In the dashboard, the details of `webfrontend` show references to `catalog-api` and `basket-api`, and to no other service.
- [x] The Cart menu link opens `https://localhost:7145/cart`, which shows "Your cart is empty".
- [x] Add product 1 twice and product 2 once. The commands print no error:

  ```powershell
  foreach ($productId in 1, 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
  }
  ```

- [x] Refreshing `/cart` shows Mechanical Keyboard at `$89.90` with quantity 2, Wireless Mouse at `$39.50` with quantity 1, and a total of `$219.30`.
- [x] On the dashboard's Traces page, in the newest `webfrontend` trace for `GET /cart`, `webfrontend` makes one call, to `basket-api`. The calls to `catalog-api` come from `basket-api`.
- [x] Stop `catalog-api` in the dashboard. `curl.exe -k -s -o NUL -w "%{http_code}" https://localhost:7145/cart` prints `500` once the retries have run out. Start `catalog-api` again: a few seconds after it is healthy, `/cart` shows the same lines and total.
- [x] The user ID is in one place. This command prints exactly one line, from `DemoUser.cs`:

  ```powershell
  Get-ChildItem source/EShopClaude.Web -Recurse -Include *.cs, *.razor | Select-String -Pattern 'demo' -SimpleMatch -CaseSensitive
  ```

## References

- [PROJECT.md](../../PROJECT.md): section 2 (service discovery, separate types per service and failure handling), section 4 (`GET /baskets/{userId}` and the demo user), section 7 (Storefront), section 9 (left out on purpose) and section 11 (US dollar prices).
- [PLAN.md](../../PLAN.md): step 5.2 (Use the cart).
