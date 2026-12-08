# ReUse — Endpoint table

> Step 3 of the ReUse REST API design. It builds on the inventory ([01-inventory.md](01-inventory.md)) and the URI tree ([02-uri-tree.md](02-uri-tree.md)).
> Each row has a sample response body in [03-response-examples.md](03-response-examples.md).

## Common conventions

- **Format:** JSON, field names in English `camelCase`, consistent with the URIs.
- **Pagination** of collections: `page` (starting at 1) and `pageSize` (20 by default, 100 at most) parameters. The response is a `{ data, page, pageSize, totalItems }` envelope.
- **Item mode:** `donation`, `loan` or `exchange`.
- **Exchange status:** `suggested` (waiting for acceptances), `completed` (all participants have accepted) or `cancelled`.
- **Errors:** *problem details* format (RFC 9457), `Content-Type: application/problem+json`. Each error has a `type` of the form `/problems/<name>` (see the [error catalogue](#error-catalogue)).
- **Common errors**, not repeated in the table:
  - `401` for any route that requires being signed in;
  - `403` when the caller is signed in but does not have the role shown in the "Who" column.
- **Who:** *anyone* = visitors included; *member* = signed-in user; *admin* = administrator / moderator; *system* = suggestion engine or expiration job.

## Table

### Users and wishes

| Method | Path | Who | Request body | Success | Expected errors |
|---|---|---|---|---|---|
| `GET` | `/users` | admin | none · pagination `page`, `pageSize` | `200` paginated list | `422` invalid pagination |
| `POST` | `/users` | visitor | `displayName`, `email`, `password` | `201` + `Location` | `409` email already used · `422` invalid field |
| `GET` | `/users/{id}` | anyone | none | `200` public profile | `404` |
| `PATCH` | `/users/{id}` | the user themself, admin | `displayName` | `200` profile | `404` · `422` invalid field |
| `GET` | `/users/{id}/wishes` | the user themself, system (engine) | none | `200` list of wishes | `404` |
| `POST` | `/users/{id}/wishes` | the user themself | `title`, `category` | `201` wish created (no `Location`) | `404` · `422` invalid field |
| `PUT` | `/users/{id}/wishes` | the user themself | full array of `{ title, category }` | `200` new list | `404` · `422` invalid field |

### Items, passport and transfers

| Method | Path | Who | Request body | Success | Expected errors |
|---|---|---|---|---|---|
| `GET` | `/items` | anyone | none · filters `mode`, `available`, `category`, `ownerId` + pagination | `200` paginated list | `422` invalid filter |
| `POST` | `/items` | member (becomes the owner) | `title`, `description`, `category`, `mode` | `201` + `Location` | `422` invalid field |
| `GET` | `/items/{id}` | anyone | none | `200` item | `404` |
| `PATCH` | `/items/{id}` | owner, admin | `title`, `description`, `category`, `mode`, `available` (all optional) | `200` item | `404` · `409` item engaged · `422` invalid field |
| `GET` | `/items/{id}/passport` | anyone | none | `200` passport | `404` |
| `GET` | `/items/{id}/transfers` | current owner, admin | none | `200` list of transfers | `404` |
| `POST` | `/items/{id}/transfers` | owner (donation) · system (completed exchange) | `reservationId` (donation) **or** `exchangeId` (exchange) | `201` transfer created (no `Location`) | `404` · `409` already transferred · `422` invalid reservation or exchange |

### Reservations

| Method | Path | Who | Request body | Success | Expected errors |
|---|---|---|---|---|---|
| `GET` | `/reservations` | member (their own, as requester or as owner), admin (all) | none · filters `itemId`, `role` (`requester` or `owner`), `cancelled` + pagination | `200` paginated list | `422` invalid filter |
| `POST` | `/reservations` | member (becomes the requester) | `itemId`, `message` (optional); for a loan: `startDate`, `endDate` | `201` + `Location` | `409` item unavailable · `422` unknown item, own item, `exchange` mode or invalid period |
| `GET` | `/reservations/{id}` | requester, item owner, admin | none | `200` reservation | `404` |
| `POST` | `/reservations/{id}/cancellation` | requester, item owner, system (expiration) | `reason` (optional) | `201` cancellation + `Location` | `404` · `409` already cancelled · `409` already concluded |
| `GET` | `/reservations/{id}/cancellation` | requester, item owner, admin | none | `200` cancellation | `404` unknown or non-cancelled reservation |

### Exchanges

| Method | Path | Who | Request body | Success | Expected errors |
|---|---|---|---|---|---|
| `GET` | `/exchanges` | member (those they take part in), admin (all) | none · filter `status` (`suggested`, `completed`, `cancelled`) + pagination | `200` paginated list | `422` invalid filter |
| `POST` | `/exchanges` | system (suggestion engine) | `participants`: array of `{ userId, givesItemId, receivesItemId }` | `201` + `Location` (status `suggested`) | `409` item already engaged · `422` inconsistent participants |
| `GET` | `/exchanges/{id}` | participants, admin | none | `200` exchange | `404` |
| `GET` | `/exchanges/{id}/acceptances` | participants, admin | none | `200` list of acceptances | `404` |
| `POST` | `/exchanges/{id}/acceptances` | participant (for themself) | none (the participant is taken from authentication) | `201` acceptance created (no `Location`) | `404` · `409` already accepted · `409` exchange closed |
| `POST` | `/exchanges/{id}/cancellation` | participant (decline or cancel), system (expiration) | `reason` (optional) | `201` cancellation + `Location` | `404` · `409` already cancelled · `409` exchange concluded |
| `GET` | `/exchanges/{id}/cancellation` | participants, admin | none | `200` cancellation | `404` unknown or non-cancelled exchange |

## Business rules carried by the table

- **No `DELETE /items/{id}`:** to withdraw an item, set `available` to `false`. The item and its passport are kept, since the passport outlives its owner.
- **Wishes:** the tree has no URI for a single wish (at most 2 levels). A wish is added with `POST`; wishes are modified or removed by replacing the whole list with `PUT`.
- **Sub-resources without their own URI** (wish, transfer, acceptance): the `201` response returns the created resource in its body, but without a `Location` header, since there is no URI to put in it.
- **Transfers:** for a **donation**, the owner confirms the handover by creating the transfer from the reservation. For an **exchange**, the system creates one transfer per item once the last participant has accepted. A **loan** never creates a transfer (`422`).
- **Acceptance:** once every participant has accepted, the exchange moves to `completed` and the transfers are created.
- **Declining a suggestion:** a participant declines by creating the exchange's `cancellation`. The expiration job uses the same resource to close a suggestion left unanswered.
- **Reserving an item in `exchange` mode:** refused (`422`). Such items only move through exchanges.

## Error catalogue

| Status | `type` | When |
|---|---|---|
| `401` | `/problems/unauthenticated` | Protected route called without being signed in |
| `403` | `/problems/forbidden` | Signed in, but without the required role |
| `404` | `/problems/not-found` | Resource in the path not found |
| `422` | `/problems/validation-error` | Invalid field or filter; per-field details in `errors` |
| `409` | `/problems/email-already-used` | Sign-up with an email already taken |
| `409` | `/problems/item-unavailable` | Reservation of an unavailable or already reserved item |
| `409` | `/problems/item-engaged` | Item involved in an ongoing reservation or exchange (update, new suggestion) |
| `422` | `/problems/own-item` | Reservation of one's own item |
| `422` | `/problems/mode-mismatch` | Reservation of an `exchange` item, or transfer requested for a loan |
| `422` | `/problems/invalid-period` | Loan period missing or inconsistent |
| `422` | `/problems/inconsistent-participants` | Exchange whose given and received items do not match |
| `409` | `/problems/already-cancelled` | Cancellation of a reservation or exchange already cancelled |
| `409` | `/problems/already-concluded` | Cancellation of a reservation or exchange already concluded |
| `409` | `/problems/already-accepted` | Second acceptance by the same participant |
| `409` | `/problems/exchange-closed` | Acceptance of a cancelled or concluded exchange |
| `409` | `/problems/already-transferred` | Transfer already created for this reservation or exchange |

## Open points

- **End of a loan:** returning the item has no resource; deliberately out of scope for now (laziness).
- **Account deletion** (`DELETE /users/{id}`): not planned, as it is not in the inventory. To be decided, notably for GDPR.
- **Owner approval of a reservation:** the inventory has no "accept a reservation" action. As things stand, a reservation is valid as soon as it is created, and the owner can cancel it.
- **Exchange proposed by a member:** only the suggestion engine can create an exchange (`POST /exchanges`).
