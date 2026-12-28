# basket-api 04: Checkout

**Status:** Not started

## Goal

Turn a basket into an order at current prices, then empty the basket. Creating the order and deleting the basket are one spec because an order that leaves its basket full would invite a duplicate order.

## Depends on

- basket-api 03: View basket
- ordering-api 03: Get order
- The retry fix in `ServiceDefaults` (open from `PLAN.md` step 1.1). Without it, a retried `POST /orders` could create two orders. It changes a shared project, so it needs its own branch.

## Scope

- [ ] AppHost: `basket-api` references and waits for `ordering-api`.
- [ ] Typed Ordering client using service discovery (`https+http://ordering-api`), with its own request and response types.
- [ ] `POST /baskets/{userId}/checkout` loads the basket, gets current names and prices from Catalog.Api, creates the order, then deletes the basket.
- [ ] Return `200` with `{ "orderId": "..." }`.
- [ ] Return `400` if the basket is empty, without calling another service.

## Explicit non-goals

- No undoing, extra retries, fallbacks or idempotency.
- No payment, message broker or events.
- No changes to Ordering.Api, Catalog.Api or `ServiceDefaults`.
- No storefront page.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] Checkout returns `200` and an order ID, and `GET /orders/{id}` on Ordering.Api shows the right lines and total.
- [ ] The basket is empty afterwards.
- [ ] Checking out an empty basket returns `400`, and no order is created.
- [ ] With `ordering-api` stopped, checkout fails with an error and the basket keeps its items.
- [ ] One trace in the dashboard spans Basket, Catalog and Ordering.

## References
