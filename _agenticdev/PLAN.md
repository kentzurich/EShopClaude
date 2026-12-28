# EShopClaude build plan

This plan sets the build order. [PROJECT.md](PROJECT.md) remains the source for contracts and scope.

**Every step:** one feature branch from `master`, and `dotnet build source/EShopClaude.sln` passes before merging. Running the app needs Docker.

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

**2.2 Catalog data and seed** (`feature/catalog-data`)
- Catalog.Api: add the `Product` entity, the EF Core context, `EnsureCreated` at startup and about eight products if the table is empty.
- AppHost: `catalog-api` references and waits for `catalogdb`.
- Touches: Catalog.Api, AppHost
- Verify: build; pgAdmin shows the products with two-decimal prices; an AppHost restart gives the same set.

## 3. Microservices

**3.1 Catalog.Api endpoints** (`feature/catalog-api`)
- Add `GET /products`, ordered by ID, and `GET /products/{id}`.
- Touches: Catalog.Api
- Verify: build; HTTP checks return the list, one product, and 404 for an unknown ID.

**3.2 Ordering.Api** (`feature/ordering-api`)
- Add the order and order line entities, the EF Core context and `EnsureCreated`.
- Add `POST /orders`, where the server sets the ID, UTC date and total, and `GET /orders/{id}`.
- AppHost: `ordering-api` references and waits for `orderingdb`.
- Touches: Ordering.Api, AppHost
- Verify: build; POST returns 201 and an ID; GET returns the same lines and correct total; an unknown ID gives 404; pgAdmin shows the rows.

**3.3 Basket.Api storage** (`feature/basket-api`)
- Store baskets as JSON through `IDistributedCache`, key `basket:{userId}`, product IDs and quantities only, no expiry.
- Add `POST /baskets/{userId}/items` and `DELETE /baskets/{userId}/items/{productId}`.
- AppHost: `basket-api` references and waits for `redis`.
- Touches: Basket.Api, AppHost
- Verify: build; both return 204; adding twice gives quantity 2 in Redis (checked with `redis-cli`); deleting a missing line still gives 204.

## 4. Service communication (Basket.Api)

**4.1 Basket to Catalog** (`feature/basket-view`)
- Add a typed Catalog client using service discovery, and `GET /baskets/{userId}` with current names, prices and total.
- Touches: Basket.Api
- Verify: build; HTTP checks cover a filled basket and an unknown user (empty basket); the trace shows one Catalog call per line.

**4.2 Checkout** (`feature/checkout`)
- Add a typed Ordering client and `POST /baskets/{userId}/checkout`: load basket, get current prices, create order, then delete the basket.
- Touches: Basket.Api
- Verify: build; checkout returns an order ID, the order is readable and the basket is empty; an empty basket gives 400; with Ordering stopped, checkout fails and the basket stays; one trace spans Basket, Catalog and Ordering.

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
- **Basket split:** viewing a basket needs Catalog, so `GET /baskets/{userId}` is in step 4.1, not 3.3.
- **Automated tests:** the only test arrives in 6.1, as `PROJECT.md` specifies. Until then, steps rely on builds and manual checks.
