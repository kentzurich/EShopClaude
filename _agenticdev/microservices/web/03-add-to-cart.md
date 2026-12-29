# web 03: Add to cart

**Status:** Done (ea280b93eb4c7984197dea5a35499f34884b6cf2)

## Goal

Let the shopper put a product in the cart from the Products page. The form post and its redirect to the cart are one spec because the check that a refresh doesn't add the product again needs both.

## Depends on

- web 01: List products
- web 02: View cart
- basket-api 01: Add item

## Context

- `Products.razor` at `/` lists every product in a table with the columns Name, Description and Price. It has no form. `Cart.razor` at `/cart` shows the demo user's basket. No page in Web has a form post yet, so this spec sets the pattern for web 04 and web 06.
- `CatalogProduct` has `Name`, `Description` and `Price`. Catalog.Api also returns `id`, which Web doesn't read yet.
- `BasketClient` has one method, `GetBasketAsync`. It is already registered in `Program.cs`, and `DemoUser.Id` holds the user ID.
- Basket.Api adds a product at `POST /baskets/{userId}/items` with the body `{ "productId": 1 }`. It adds the product, or raises its quantity by 1, and returns `204`. It never calls Catalog.Api.
- `ServiceDefaults` already turns off retries for POST, so a slow call can't add a product twice.
- `Program.cs` already calls `UseAntiforgery()`. A form post without an antiforgery token gets `400`.

## Scope

- [x] The Basket client can add a product. It sends only the product ID.
- [x] Every product on `/` has an **Add to cart** button, in a form with a unique name (`add-{productId}`).
- [x] The form post adds the product for the demo user, then redirects to `/cart`.

## Response

`GET /` returns the same page as before, with a fourth column after Price. Its heading is empty, and each row holds one form with an **Add to cart** button, styled with the Bootstrap classes `btn btn-primary`.

Each form posts to `/` and is named `add-{productId}`, for example `add-2`. The form name alone tells the page which product to add, so the form has no field for the product ID, name or price.

| Case | Result of `POST /` |
|---|---|
| The product is added | a redirect to `/cart` |
| Basket.Api is unavailable or returns an error | `500`, without a retry and without a redirect |
| Catalog.Api is unavailable | `500`, once the default retries for GET have run out; nothing is added |

- `CatalogProduct` gets the field `Id` (`int`), read from `id`.
- The Basket client sends `{ "productId": 2 }`, where `productId` is an `int`, to `/baskets/demo/items`.
- To find the submitted form, Blazor renders the product list again. Each press therefore makes one `GET /products` call to Catalog.Api before the `POST` to Basket.Api. This is accepted: `PROJECT.md` section 2 says that adding never calls Catalog.Api, which describes Basket.Api, not this page.
- The form is an ordinary browser post, without Blazor's enhanced form handling.
- Web stores nothing, so there is no database schema and no connection string.

## Tasks

1. Add `Id` to `CatalogProduct`.
2. Add a method to `BasketClient` that posts a product ID to `/baskets/{userId}/items` for the demo user. An unsuccessful response throws.
3. In `Products.razor`, add the fourth column, with one form per product: the unique form name, an antiforgery token and the **Add to cart** button.
4. In `Products.razor`, handle the form post: add that form's product, then redirect to `/cart`.
5. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Web/CatalogProduct.cs`
- `source/EShopClaude.Web/BasketClient.cs`
- `source/EShopClaude.Web/Components/Pages/Products.razor`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- Only the Products page shows prices from Catalog.Api. Every other page shows only the prices that Basket.Api and Ordering.Api return. No page asks Catalog.Api for a price again, and none sends a price to a service.
- Checkout is one call to Basket.Api. No page calls Ordering.Api to create anything.
- No page reads a database.
- Nothing from `PROJECT.md` section 9, "Left out on purpose".
- No interactive rendering and no output caching.
- No changes to Catalog.Api, Basket.Api, Ordering.Api or `ServiceDefaults`.
- No quantity field and no cart badge.
- No AppHost change. The references to `catalog-api` and `basket-api` already exist.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, on a fresh `aspire run`.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] On `https://localhost:7145/`, each of the eight products has an **Add to cart** button.
- [x] Pressing it for Wireless Mouse opens `/cart`, which shows one line: Wireless Mouse at `$39.50`, quantity 1, total `$39.50`. This proves that each button adds its own product.
- [x] Going back to `/` and pressing it for Wireless Mouse again shows quantity 2 and a total of `$79.00`, still on one line.
- [x] Refreshing `/cart` twice shows no resubmission warning, and the quantity stays 2.
- [x] On the dashboard's Traces page, the newest `webfrontend` trace for `POST /` contains one call, `GET /products` to `catalog-api`. Blazor records the button's handler as a separate trace: the newest `Event onsubmit` trace contains exactly one `POST` to `basket-api`, to `/baskets/demo/items`.
- [x] A failed press adds nothing. Open `/`, stop `catalog-api` in the dashboard, then press **Add to cart** for Wireless Mouse. Once the retries have run out, the browser shows an error, and its developer tools (Network tab) show status `500` for the `POST` to `/`. Start `catalog-api` again: a few seconds after it is healthy, `/cart` still shows Wireless Mouse with quantity 2.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (no retries for unsafe methods, and failure handling), section 4 (`POST /baskets/{userId}/items` and the demo user), section 7 (Storefront: form posts, redirects and unique form names) and section 9 (left out on purpose).
- [PLAN.md](../../PLAN.md): step 5.2 (Use the cart).
