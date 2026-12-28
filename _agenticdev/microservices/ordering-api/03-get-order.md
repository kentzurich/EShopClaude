# ordering-api 03: Get order

**Status:** Not started

## Goal

Let callers read an order back by its ID, which the storefront's order page needs after checkout.

## Depends on

- ordering-api 02: Create order

## Scope

- [ ] `GET /orders/{id}` returns `200` with `id`, `userId`, `createdAt`, `total` and `lines`.
- [ ] An unknown ID returns `404`.

## Explicit non-goals

- No order list or lookup by user.
- No changing or cancelling an order.
- No storefront page.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] After a `POST /orders`, `GET /orders/{id}` returns `200` with the same lines, the correct total and a UTC date.
- [ ] `GET /orders/{id}` with an unused GUID returns `404`.

## References
