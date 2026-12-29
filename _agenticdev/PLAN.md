# EShopClaude build plan

This plan sets the build order. [PROJECT.md](PROJECT.md) remains the source for contracts and scope.

**Every step:** one feature branch from `main`, and `dotnet build source/EShopClaude.sln` passes before merging. Running the app needs Docker.

## 1. Project skeleton

**1.1 Clean up the starter** (`feature/cleanup-starter`)
- Web: remove the Weather and Counter pages, `WeatherApiClient`, output caching and their menu links.
- Solution: remove `EShopClaude.ApiService` and `WeatherForecastTests`, plus every reference to them.
- ServiceDefaults: turn off retries for unsafe HTTP methods. README: change .NET 11 to .NET 10.
- Touches: Web, ApiService, AppHost, ServiceDefaults, Tests, README
- Verify: build; `aspire run` shows a healthy `webfrontend`; a search finds no Weather or Counter leftovers.

**1.2 Add the three services** (`feature/service-skeleton`)
- Catalog.Api, Ordering.Api, Basket.Api: create empty minimal APIs with the service defaults, problem details, exception handler and health endpoints. Add them to the solution.
- AppHost: add `catalog-api`, `ordering-api` and `basket-api` with health checks. Basket references and waits for the other two; Web references and waits for all three. Only Web is external.
- Touches: the three new projects, AppHost, solution
- Verify: build; `aspire run` shows all four projects healthy; `/health` returns 200 on each.

## 2. Data persistence

**2.1 Add the data resources** (`feature/data-resources`)
- **2.1.1 PostgreSQL:** AppHost: add `Aspire.Hosting.PostgreSQL` and the `postgres` server with pgAdmin, `catalogdb` and `orderingdb`. Use no data volume.
- **2.1.2 Redis:** AppHost: add `Aspire.Hosting.Redis` and the `redis` resource. Use no data volume.
- **2.1.3 Client packages:** add package references only, no code: `Aspire.Npgsql.EntityFrameworkCore.PostgreSQL` in Catalog.Api and Ordering.Api, `Aspire.StackExchange.Redis.DistributedCaching` in Basket.Api.
- **2.1.4 Verify:** run the checks below.
- Touches: AppHost, Catalog.Api, Ordering.Api, Basket.Api
- Verify: build; all resources are healthy in the dashboard; pgAdmin opens and lists both databases; `redis-cli ping` answers.
- The APIs are not connected to their stores yet. Steps 2.2, 3.2 and 3.3 each add that wiring.

**2.2 Catalog data and seed**
- Now part of step 3.1.

## 3. Microservices

Build the services in this order, and each service's specs in number order. The specs hold the scope and checks, with one branch per spec. Branch names and status are in the [specs README](microservices/README.md).

**3.1 Catalog.Api**
- Owns: the products, their seed data and read-only access to them.
- Specs in [microservices/catalog-api/](microservices/catalog-api/):
  - `01-product-store.md`
  - `02-seed-products.md`
  - `03-list-products.md`
  - `04-get-product.md`

**3.2 Ordering.Api**
- Owns: the orders, including the names and prices copied at checkout.
- Specs in [microservices/ordering-api/](microservices/ordering-api/):
  - `01-order-store.md`
  - `02-create-order.md`
  - `03-get-order.md`
  - `04-list-orders.md`

**3.3 Basket.Api**
- Owns: the baskets and the checkout flow.
- Specs in [microservices/basket-api/](microservices/basket-api/):
  - `01-add-item.md`
  - `02-remove-item.md`
  - `03-view-basket.md`
  - `04-checkout.md`

## 4. Service communication (Basket.Api)

Now part of step 3.3, in specs `03-view-basket.md` and `04-checkout.md`.

## 5. Storefront (Web)

All pages use static server rendering, and every action is a form post followed by a redirect.

**5.1 List products** (`feature/products-page`)
- Add the Catalog client, and make `/` the Products page. Name the menu link Products.
- Touches: Web
- Verify: build; the browser shows every seeded product with its description and US dollar price.

**5.2 Use the cart** (`feature/cart-page`)
- Add the Basket client, the `"demo"` user constant, **Add to cart** with a unique form name per product, `/cart` with **Remove**, and the Cart menu link.
- Touches: Web
- Verify: build; in the browser, add twice, remove, and see "Your cart is empty"; refreshing never repeats an action.

**5.3 Check out and see the order** (`feature/order-page`)
- Add the Ordering client, **Checkout** (hidden when the cart is empty) and `/orders/{id}` with a link back to the products.
- Touches: Web
- Verify: build; checkout lands on the order with the right lines, total and UTC date; an unknown ID shows "Order not found".

**5.4 List orders** (`feature/orders-page`)
- Add `/orders` with the date and total of each order, newest first, a link from each to `/orders/{id}`, and the Orders menu link. Reuse the Ordering client from 5.3.
- Touches: Web
- Verify: build; on a fresh run the page shows "No orders yet"; after two checkouts it lists both, newest first, and each link opens the right order.

## 6. End-to-end verification

**6.1 End-to-end test** (`feature/e2e-test`)
- Use `Aspire.Hosting.Testing` to start the AppHost, then run the journey in `PROJECT.md` section 8 through the APIs.
- Touches: Tests
- Verify: `dotnet test source/EShopClaude.sln` passes with Docker running.

**6.2 Full journey** (no branch unless a fix is needed)
- Click through products, cart, checkout and order in the browser on a fresh `aspire run`.
- Verify: the cart is empty afterwards, traces cross all four projects without errors, and pgAdmin shows the order.

## Notes

- **Build order:** `PROJECT.md` section 10 builds each page with its service. This plan replaces that order: the storefront pages come after all the services.
- **Automated tests:** the only test arrives in 6.1, as `PROJECT.md` specifies. Until then, steps rely on builds and manual checks.
