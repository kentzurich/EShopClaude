# ordering-api 04: List orders

**Status:** Done (fb9fbbc841686605e459f8f0e77c3e86949b17d3)

## Goal

Let callers get every order of one user in one call, which the storefront's Orders page needs. Until now an order could be found again only by its link.

## Depends on

- ordering-api 03: Get order

## Context

- `EShopClaude.Ordering.Api` saves an order at `POST /orders` and returns one at `GET /orders/{id}`. No endpoint returns more than one order.
- `GET /orders/{id}` returns the `Order` entity directly. This endpoint returns a list of the same entity, without a separate response type, as `GET /products` does in Catalog.Api.
- `Order.Lines` is mapped with `OwnsMany`, so EF Core always loads the lines with their order.
- The AppHost already connects `ordering-api` to `orderingdb`, so this spec doesn't change the AppHost, the tables or the packages.
- Nothing calls this endpoint yet. The storefront's Orders page will, from `PLAN.md` step 5.4.

## Scope

- [x] `GET /orders?userId={userId}` returns `200` with an array of that user's orders, newest first.
- [x] Each order has the same shape as in `GET /orders/{id}`, including its lines.
- [x] A user with no orders gets `200` with an empty array.
- [x] A missing `userId` returns `400`.

## Response

`GET /orders` takes the user ID in the required query parameter `userId`. It returns `200` and a JSON array:

```json
[
  {
    "id": "0b0e5c1e-6d0b-4b53-9a55-0d4f6f2f7c11",
    "userId": "demo",
    "createdAt": "2026-12-28T10:15:00Z",
    "total": 179.80,
    "lines": [
      { "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }
    ]
  }
]
```

| Field | C# type | Value |
|---|---|---|
| `id` | `Guid` | the order ID |
| `userId` | `string` | the requested user ID |
| `createdAt` | `DateTime` | the creation time in UTC, ending in `Z`; it can include fractions of a second |
| `total` | `decimal` | as saved, not calculated again |
| `lines` | `List<OrderLine>` | every line of the order, each with `productId` (`int`), `productName` (`string`), `unitPrice` (`decimal`) and `quantity` (`int`) |

The orders are sorted by `createdAt`, newest first. The order of the lines within an order is not guaranteed. The user ID must match exactly, including upper and lower case.

A user ID without orders returns `200` and `[]`, because Ordering.Api doesn't know which users exist. An unexpected failure gives the standard `500` problem details.

## Tasks

1. In `Program.cs`, map `GET /orders` with a required `userId` query parameter to a query that filters by user and sorts by `CreatedAt`, newest first.
2. Check that a missing `userId` gives `400`. In Development, minimal APIs throw an exception for it, which `UseExceptionHandler()` might turn into `500`. If it does, set `RouteHandlerOptions.ThrowOnBadRequest` to `false`.
3. Run every check in the Definition of Done.

## Files touched

- `source/EShopClaude.Ordering.Api/Program.cs`

On completion, also update the status in this file and in `_agenticdev/microservices/README.md`, and "Current state" in `CLAUDE.md`.

## Explicit non-goals

- No endpoint that lists the orders of all users.
- No paging, sorting options or other filters.
- No shorter order shape without lines.
- No check that the caller is that user. There is no login.
- No database index on the user ID.
- No storefront page.

## Definition of Done

Run the commands from the repository root in PowerShell, with Docker running. Run the checks in order, in the same PowerShell window and only once per `aspire run`, because later checks use the orders created here.

- [x] `dotnet build source/EShopClaude.sln` ends with `0 Error(s)`.
- [x] `aspire run --apphost source/EShopClaude.AppHost/EShopClaude.AppHost.csproj` starts the app, and the dashboard shows every resource running and healthy.
- [x] Create two orders for `list-a` and one for `list-b`. Each call prints an ID:

  ```powershell
  function New-TestOrder($user, $lines) {
    $body = '{ "userId": "' + $user + '", "lines": [ ' + $lines + ' ] }'
    (Invoke-RestMethod -Method Post -Uri http://localhost:5473/orders -ContentType 'application/json' -Body $body).id
  }
  $a1 = New-TestOrder 'list-a' '{ "productId": 1, "productName": "Mechanical Keyboard", "unitPrice": 89.90, "quantity": 2 }, { "productId": 2, "productName": "Second line", "unitPrice": 24.50, "quantity": 3 }'
  $b1 = New-TestOrder 'list-b' '{ "productId": 3, "productName": "Other user", "unitPrice": 5.00, "quantity": 1 }'
  $a2 = New-TestOrder 'list-a' '{ "productId": 4, "productName": "Newest order", "unitPrice": 10.00, "quantity": 1 }'
  $a1; $b1; $a2
  ```

- [x] `curl.exe -i "http://localhost:5473/orders?userId=list-a"` returns `200`, `Content-Type: application/json` and exactly two orders:
  - The first has the ID in `$a2`, `total` `10.00` and only the `Newest order` line.
  - The second has the ID in `$a1`, `total` `253.30` and its two lines, in any order.
  - Both have only the fields `id`, `userId`, `createdAt`, `total` and `lines`, and `userId` is `list-a`.
- [x] `curl.exe "http://localhost:5473/orders?userId=list-b"` returns exactly one order, with the ID in `$b1` and `total` `5.00`.
- [x] `curl.exe -i "http://localhost:5473/orders?userId=nobody"` returns `200` and `[]`.
- [x] `curl.exe -i http://localhost:5473/orders` returns `400`.
- [x] `curl.exe -i "http://localhost:5473/orders/$a1"` still returns `200` and that single order.

## References

- [PROJECT.md](../../PROJECT.md): section 5 (Ordering.Api), section 7 (Storefront, the Orders page), section 9 (left out on purpose) and section 11 (assumptions on IDs, prices and dates).
- [PLAN.md](../../PLAN.md): step 3.2 (Ordering.Api) and step 5.4 (the page that will use this).
