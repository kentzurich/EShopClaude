# ordering-api 03: Get order

**Status:** Done (077c29a355b96633a34b7c04e10a3edf62002bc2)

## Goal

Let callers read an order back by its ID, which the storefront's order page needs after checkout.

## Depends on

- ordering-api 02: Create order

## Context

- `EShopClaude.Ordering.Api` saves an order at `POST /orders` and returns its ID with a `Location` header of `/orders/{id}`. That link gives `404`, because no endpoint reads an order yet.
- The `Order` class has exactly the fields that `PROJECT.md` section 5 lists for the response, and `OrderLine` has exactly the fields of a line. The endpoint returns the `Order` entity directly, without a separate response type, as `GET /products/{id}` does in Catalog.Api.
- `Order.Lines` is mapped with `OwnsMany`, so EF Core always loads the lines with their order.
- The AppHost already connects `ordering-api` to `orderingdb`, so this spec doesn't change the AppHost, the tables or the packages.
- Nothing calls this endpoint yet. The storefront's order page will, from `PLAN.md` step 5.3.

## Scope

- [x] `GET /orders/{id}` returns `200` with `id`, `userId`, `createdAt`, `total` and `lines`.
- [x] An unknown ID returns `404`.

## Response

`GET /orders/{id}` takes the order ID, a GUID, in the path. If the order exists, it returns `200` and one JSON object:

```json
{
  "id": "0b0e5c1e-6d0b-4b53-9a55-0d4f6f2f7c11",
  "userId": "demo",
  "createdAt": "2026-12-28T10:15:00Z",
  "total": 179.80,
  "lines": [
    { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }
  ]
}
```

| Field | C# type | Value |
|---|---|---|
| `id` | `Guid` | the order ID |
| `userId` | `string` | as saved |
| `createdAt` | `DateTime` | the creation time in UTC, ending in `Z`; it can include fractions of a second |
| `total` | `decimal` | as saved, not calculated again |
| `lines` | `List<OrderLine>` | every line of the order, each with `productId` (`int`), `productName` (`string`), `unitPrice` (`decimal`) and `quantity` (`int`) |

The order of the lines is not guaranteed.

If no order has that ID, it returns `404` with an empty body. An ID that is not a GUID doesn't match the route, so it also gives `404`. An unexpected failure gives the standard `500` problem details.

## Tasks

1. In `Program.cs`, map `GET /orders/{id:guid}` to a lookup by primary key that returns the order with its lines, or `404` if there is none.
2. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Ordering.Api/Program.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No order list or lookup by user.
- No changing or cancelling an order.
- No storefront page.
- No sorting of the lines.
- No check that the order belongs to the caller. There is no login, and an order is found only by its link.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, in the same PowerShell window, because later checks use `$first`.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] Create an order with two lines, then read it back through its `Location` link:

  ```powershell
  $body = '{ "userId": "demo", "lines": [ { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }, { "productId": 9999, "productName": "Not in the catalog", "unitPrice": 24.50, "quantity": 3 } ] }'
  $first = Invoke-WebRequest -UseBasicParsing -Method Post -Uri http://localhost:5473/orders -ContentType 'application/json' -Body $body
  $first.Content
  (Get-Date).ToUniversalTime().ToString('o')
  curl.exe -i "http://localhost:5473$($first.Headers.Location)"
  ```

  The last command returns `200` and `Content-Type: application/json`. The body has only the fields `id`, `userId`, `createdAt`, `total` and `lines`:
  - `id` is the GUID printed by `$first.Content`.
  - `userId` is `demo`, and `total` is `253.30`.
  - `createdAt` ends in `Z` and is within a minute of the printed UTC time.
  - `lines` has exactly these two lines, in any order, with no other fields:

  | productId | productName | unitPrice | quantity |
  |---|---|---|---|
  | 1 | Mechanical Keyboard | 89.90 | 2 |
  | 9999 | Not in the catalog | 24.50 | 3 |

- [x] A second order doesn't mix with the first. The first `curl.exe` returns `total` `10.00` and only the `Second order` line; the second returns the first order, unchanged:

  ```powershell
  $body = '{ "userId": "demo", "lines": [ { "productId": 2, "productName": "Second order", "unitPrice": 10.00, "quantity": 1 } ] }'
  $second = Invoke-WebRequest -UseBasicParsing -Method Post -Uri http://localhost:5473/orders -ContentType 'application/json' -Body $body
  curl.exe "http://localhost:5473$($second.Headers.Location)"
  curl.exe "http://localhost:5473$($first.Headers.Location)"
  ```

- [x] `curl.exe -i http://localhost:5473/orders/00000000-0000-0000-0000-000000000000` returns `404`.
- [x] `curl.exe -i http://localhost:5473/orders/abc` returns `404`.

## References

- [PROJECT.md](../../PROJECT.md): section 5 (Ordering.Api), section 7 (Storefront, the order page), section 9 (left out on purpose) and section 11 (assumptions on IDs, prices and dates).
- [PLAN.md](../../PLAN.md): step 3.2 (Ordering.Api).
