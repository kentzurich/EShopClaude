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

Build the storefront like a fourth service, with its specs in number order. The specs hold the scope and checks, with one branch per spec. Branch names and status are in the [specs README](microservices/README.md).

- Owns: the pages and the `"demo"` user constant. It calls the three services and never changes them.
- All pages use static server rendering, and every action is a form post followed by a redirect.
- The specs are in [microservices/web/](microservices/web/).

**5.1 List products**
- `01-list-products.md`

**5.2 Use the cart**
- `02-view-cart.md`
- `03-add-to-cart.md`
- `04-remove-from-cart.md`

**5.3 Check out and see the order**
- `05-view-order.md`
- `06-checkout.md`

**5.4 List orders**
- `07-list-orders.md`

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
