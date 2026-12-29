# web 04: Remove from cart

**Status:** Done (474f9247b98e627fb63c94682eed9c5bb3643f69)

## Goal

Let the shopper take a product out of the cart. The form post and its redirect are one spec because the check that a refresh doesn't repeat the action needs both.

## Depends on

- web 02: View cart
- basket-api 02: Remove item

## Context

- `Cart.razor` at `/cart` shows the demo user's basket in a table with the columns Name, Unit price and Quantity, and the total in the table's footer. An empty basket shows "Your cart is empty". The page has no form.
- `Products.razor` already has the form post pattern from web 03: one form per row with a unique `@formname`, an `<AntiforgeryToken />` and an `@onsubmit` handler that calls the client and then redirects. This spec follows it.
- `BasketItem` in Web has `ProductName`, `UnitPrice` and `Quantity`. Basket.Api also returns `productId`, which Web doesn't read yet.
- `BasketClient` has `GetBasketAsync` and `AddItemAsync`. It is already registered in `Program.cs`, and `DemoUser.Id` holds the user ID.
- Basket.Api removes a product's whole line at `DELETE /baskets/{userId}/items/{productId}` and returns `204`, also if the line isn't there. It never calls Catalog.Api for this.
- `ServiceDefaults` already turns off retries for DELETE, because it is an unsafe method.

## Scope

- [x] The Basket client can remove a product's whole line.
- [x] Every line on `/cart` has a **Remove** button, in a form with a unique name (`remove-{productId}`).
- [x] The form post removes the line for the demo user, then redirects to `/cart`.

## Response

`GET /cart` returns the same page as before, with a fourth column after Quantity. Its heading and its cell in the total row are empty, and each line holds one form with a **Remove** button, styled with the Bootstrap classes `btn btn-outline-danger`. An empty cart still shows only "Your cart is empty".

Each form posts to `/cart` and is named `remove-{productId}`, for example `remove-1`. The form name alone tells the page which line to remove, so the form has no field for the product ID.

| Case | Result of `POST /cart` |
|---|---|
| The line is removed | a redirect to `/cart` |
| The line is already gone, after a double click or in an old browser tab | `400`; the cart is unchanged |
| Basket.Api is unavailable or returns an error | `500`, without a redirect; the `DELETE` is never retried |
| Catalog.Api is unavailable | `500`, once the default retries for GET have run out; nothing is removed |

- `BasketItem` gets the field `ProductId` (`int`), read from `productId`.
- The Basket client sends `DELETE /baskets/demo/items/1`, without a body.
- To find the submitted form, Blazor renders the cart again. Each press therefore makes one `GET /baskets/demo` call before the `DELETE`, and Basket.Api calls Catalog.Api to answer it. That is why a press fails when Catalog.Api is unavailable.
- The `400` is a known limit that we accept. The line's form no longer exists, so Blazor can't find it. Opening `/cart` again shows the correct cart, and no code handles this case.
- The form is an ordinary browser post, without Blazor's enhanced form handling.
- Web stores nothing, so there is no database schema and no connection string.

## Tasks

1. Add `ProductId` to `BasketItem`.
2. Add a method to `BasketClient` that sends `DELETE` to `/baskets/{userId}/items/{productId}` for the demo user. An unsuccessful response throws.
3. In `Cart.razor`, add the fourth column, with one form per line: the unique form name, an antiforgery token and the **Remove** button. Add the empty cell to the total row.
4. In `Cart.razor`, handle the form post: remove that form's line, then redirect to `/cart`.
5. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Web/BasketItem.cs`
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
- No way to lower or set a quantity. **Remove** always takes out the whole line.
- No button that empties the whole cart.
- No AppHost change. The reference to `basket-api` already exists.
- No confirmation question before removing, and no special handling of a line that is already gone.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] Add product 1 twice and product 2 once. The commands print no error:

  ```powershell
  foreach ($productId in 1, 1, 2) {
    Invoke-RestMethod -Method Post -Uri http://localhost:5472/baskets/demo/items -ContentType 'application/json' -Body "{ `"productId`": $productId }"
  }
  ```

- [x] `https://localhost:7145/cart` shows both lines, each with a **Remove** button, and a total of `$219.30`.
- [x] A failed press removes nothing. With `/cart` open, stop `catalog-api` in the dashboard, then press **Remove** for Mechanical Keyboard. Once the retries have run out, the browser shows an error, and its developer tools (Network tab) show status `500` for the `POST` to `/cart`. Start `catalog-api` again: a few seconds after it is healthy, `/cart` still shows both lines and a total of `$219.30`.
- [x] Pressing **Remove** for Mechanical Keyboard stays on `/cart`, which shows only Wireless Mouse with quantity 1 and a total of `$39.50`.
- [x] Refreshing `/cart` shows no resubmission warning, and the cart is unchanged.
- [x] On the dashboard's Traces page, in the newest `webfrontend` trace for `POST /cart`, `webfrontend` makes one call, `GET /baskets/demo` to `basket-api`. Blazor records the button's handler as a separate trace: the newest `Event onsubmit` trace contains exactly one `DELETE` to `basket-api`, to `/baskets/demo/items/1`.
- [x] Open `/cart` in a second browser tab, and leave it open. In the first tab, pressing **Remove** for Wireless Mouse shows "Your cart is empty".
- [x] In the second tab, which still shows Wireless Mouse, pressing **Remove** gives status `400` for the `POST` to `/cart` in the developer tools (Network tab). Opening `/cart` again shows "Your cart is empty".

## References

- [PROJECT.md](../../PROJECT.md): section 2 (no retries for unsafe methods, and failure handling), section 4 (`DELETE /baskets/{userId}/items/{productId}`, the basket's fields and the demo user), section 7 (Storefront: form posts, redirects and unique form names) and section 9 (left out on purpose).
- [PLAN.md](../../PLAN.md): step 5.2 (Use the cart).
