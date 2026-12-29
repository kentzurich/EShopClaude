# ordering-api 02: Create order

**Status:** Done (d3ecbe8d7268481d60b782d16e8da4b77542ffe0)

## Goal

Save an order with copies of the names and prices it receives, so that later catalog changes never affect it. Basket.Api will call this at checkout.

## Depends on

- ordering-api 01: Order store

## Context

- `EShopClaude.Ordering.Api` creates the empty `Orders` and `OrderLines` tables in `orderingdb` at startup. Its only endpoints are `/` and the health checks.
- The `Order` and `OrderLine` classes and `OrderingDbContext` already hold everything an order needs, so the tables don't change. EF Core saves the lines together with their order.
- The AppHost already connects `ordering-api` to `orderingdb`, so this spec doesn't change the AppHost and adds no package.
- Nothing calls this endpoint yet. Basket.Api will be its only caller, from basket-api 04.

## Scope

- [x] `POST /orders` accepts `userId` and `lines` (`productId`, `productName`, `unitPrice`, `quantity`).
- [x] The server sets the ID and the UTC date, and calculates the total from the lines.
- [x] Return `201` with `{ "id": "..." }` and a `Location` header of `/orders/{id}`.

## Data model

The tables stay as ordering-api 01 defines them. `POST /orders` receives:

```json
{
  "userId": "demo",
  "lines": [
    { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }
  ]
}
```

The body binds to a new `CreateOrderRequest` class with two fields: `UserId` (`string`) and `Lines` (a list of the existing `OrderLine` class). There is no separate request type for a line. The request has no ID, date or total, so a caller can't set them.

Each request saves one order:

| Field | C# type | Value |
|---|---|---|
| `Order.Id` | `Guid` | a new GUID, set by Ordering.Api |
| `Order.UserId` | `string` | as received |
| `Order.CreatedAt` | `DateTime` | the current time in UTC |
| `Order.Total` | `decimal` | the sum of `UnitPrice` × `Quantity` over all lines |
| `Order.Lines` | `List<OrderLine>` | as received |

It returns `201`, the header `Location: /orders/{id}` and this body:

```json
{ "id": "0b0e5c1e-6d0b-4b53-9a55-0d4f6f2f7c11" }
```

The `Location` link gives `404` until ordering-api 03 adds `GET /orders/{id}`. An unexpected failure gives the standard `500` problem details.

## Tasks

1. Add the `CreateOrderRequest` class.
2. In `Program.cs`, map `POST /orders` to a handler that builds the `Order` from the request, saves it, and returns `201` with the `Location` header and the ID.
3. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Ordering.Api/CreateOrderRequest.cs` (new)
- `source/EShopClaude.Ordering.Api/Program.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No `GET /orders/{id}` (ordering-api 03).
- No validation of the request. `PROJECT.md` defines no error for this endpoint, and Basket.Api rejects an empty basket itself.
- No call to Catalog.Api to check products or prices.
- No idempotency and no payment.
- No changes to Basket.Api.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the SQL in pgAdmin's Query Tool, connected to `orderingdb`. Run the checks in order on a fresh `aspire run`, so that the tables start empty.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] Creating an order with two different lines prints `201`, then `/orders/` followed by a GUID, then `{"id":"..."}` with the same GUID. Product 9999 is not in the catalog, which shows that Ordering.Api doesn't check it:

  ```powershell
  $body = '{ "userId": "demo", "lines": [ { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }, { "productId": 9999, "productName": "Not in the catalog", "unitPrice": 24.50, "quantity": 3 } ] }'
  $response = Invoke-WebRequest -UseBasicParsing -Method Post -Uri http://localhost:5473/orders -ContentType 'application/json' -Body $body
  $response.StatusCode
  $response.Headers.Location
  $response.Content
  ```

- [x] There is one order. Its `Id` is the GUID returned above, `created_utc` is the current UTC time, and the other values match the table:

  ```sql
  SELECT "Id", "UserId", "CreatedAt" AT TIME ZONE 'UTC' AS created_utc,
         now() - "CreatedAt" BETWEEN interval '0' AND interval '10 minutes' AS is_recent, "Total"
  FROM "Orders";
  ```

  | UserId | is_recent | Total |
  |---|---|---|
  | demo | true | 253.30 |

- [x] The order has exactly the two lines that were sent:

  ```sql
  SELECT l."ProductId", l."ProductName", l."UnitPrice", l."Quantity"
  FROM "OrderLines" l JOIN "Orders" o ON o."Id" = l."OrderId"
  ORDER BY l."ProductId";
  ```

  | ProductId | ProductName | UnitPrice | Quantity |
  |---|---|---|---|
  | 1 | Mechanical Keyboard | 89.90 | 2 |
  | 9999 | Not in the catalog | 24.50 | 3 |

- [x] Sending the same request again returns `201` with a different GUID, and `SELECT (SELECT count(*) FROM "Orders") AS orders, (SELECT count(*) FROM "OrderLines") AS lines;` returns `2` and `4`.

## References

- [PROJECT.md](../../PROJECT.md): section 2 (architecture and technical choices), section 5 (Ordering.Api), section 6 (checkout flow), section 9 (left out on purpose) and section 11 (assumptions on IDs, prices and dates).
- [PLAN.md](../../PLAN.md): step 3.2 (Ordering.Api).
