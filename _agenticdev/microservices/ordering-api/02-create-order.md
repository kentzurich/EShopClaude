# ordering-api 02: Create order

**Status:** Not started

## Goal

Save an order with copies of the names and prices it receives, so that later catalog changes never affect it. Basket.Api will call this at checkout.

## Depends on

- ordering-api 01: Order store

## Scope

- [ ] `POST /orders` accepts `userId` and `lines` (`productId`, `productName`, `unitPrice`, `quantity`).
- [ ] The server sets the ID and the UTC date, and calculates the total from the lines.
- [ ] Return `201` with `{ "id": "..." }`.

## Explicit non-goals

- No `GET /orders/{id}` (ordering-api 03).
- No call to Catalog.Api to check products or prices.
- No idempotency and no payment.
- No changes to Basket.Api.

## Definition of Done

- [ ] `dotnet build source/EShopClaude.sln` passes.
- [ ] `aspire run` starts every resource healthy.
- [ ] `POST /orders` with two different lines returns `201` and a GUID.
- [ ] pgAdmin shows one order with a UTC date and the correct total, and its two lines exactly as sent.

## References
