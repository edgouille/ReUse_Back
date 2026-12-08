# ReUse — Response body examples

> This file complements [03-endpoints.md](03-endpoints.md): it gives a sample success response for each row of the table, then sample errors in the *problem details* format.
> Identifiers and dates are made up.

## Users and wishes

### `GET /users` — 200

```json
{
  "data": [
    { "id": 12, "displayName": "Camille", "createdAt": "2026-09-14T10:02:00Z" },
    { "id": 13, "displayName": "Yanis", "createdAt": "2026-09-15T08:41:00Z" }
  ],
  "page": 1,
  "pageSize": 20,
  "totalItems": 2
}
```

### `POST /users` — 201

`Location: /users/12`

```json
{ "id": 12, "displayName": "Camille", "email": "camille@example.org", "createdAt": "2026-09-14T10:02:00Z" }
```

### `GET /users/{id}` — 200

Public profile: the email is not included.

```json
{ "id": 12, "displayName": "Camille", "createdAt": "2026-09-14T10:02:00Z" }
```

### `PATCH /users/{id}` — 200

```json
{ "id": 12, "displayName": "Camille D.", "email": "camille@example.org", "createdAt": "2026-09-14T10:02:00Z" }
```

### `GET /users/{id}/wishes` — 200

```json
[
  { "title": "Drill", "category": "diy", "createdAt": "2026-10-01T09:00:00Z" },
  { "title": "2-person tent", "category": "leisure", "createdAt": "2026-10-03T18:20:00Z" }
]
```

### `POST /users/{id}/wishes` — 201

```json
{ "title": "Drill", "category": "diy", "createdAt": "2026-10-01T09:00:00Z" }
```

### `PUT /users/{id}/wishes` — 200

```json
[
  { "title": "2-person tent", "category": "leisure", "createdAt": "2026-10-03T18:20:00Z" }
]
```

## Items, passport and transfers

### `GET /items` — 200

```json
{
  "data": [
    {
      "id": 301,
      "title": "16-inch kids' bike",
      "category": "sport",
      "mode": "donation",
      "available": true,
      "ownerId": 12
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalItems": 1
}
```

### `POST /items` — 201

`Location: /items/301`

```json
{
  "id": 301,
  "title": "16-inch kids' bike",
  "description": "Good condition, brakes serviced.",
  "category": "sport",
  "mode": "donation",
  "available": true,
  "ownerId": 12,
  "createdAt": "2026-10-05T14:00:00Z"
}
```

### `GET /items/{id}` — 200

Same shape as the `POST /items` response.

### `PATCH /items/{id}` — 200

```json
{
  "id": 301,
  "title": "16-inch kids' bike",
  "description": "Good condition, brakes serviced.",
  "category": "sport",
  "mode": "loan",
  "available": true,
  "ownerId": 12,
  "createdAt": "2026-10-05T14:00:00Z"
}
```

### `GET /items/{id}/passport` — 200

The passport is public: it traces the item's life without exposing the identity of its successive owners.

```json
{
  "itemId": 301,
  "createdAt": "2026-10-05T14:00:00Z",
  "entries": [
    { "type": "created", "date": "2026-10-05T14:00:00Z" },
    { "type": "transferred", "date": "2026-10-20T17:30:00Z", "via": "donation" }
  ]
}
```

### `GET /items/{id}/transfers` — 200

```json
[
  {
    "fromUserId": 12,
    "toUserId": 13,
    "reservationId": 88,
    "exchangeId": null,
    "date": "2026-10-20T17:30:00Z"
  }
]
```

### `POST /items/{id}/transfers` — 201

```json
{
  "fromUserId": 12,
  "toUserId": 13,
  "reservationId": 88,
  "exchangeId": null,
  "date": "2026-10-20T17:30:00Z"
}
```

## Reservations

### `GET /reservations` — 200

```json
{
  "data": [
    {
      "id": 88,
      "itemId": 301,
      "requesterId": 13,
      "type": "donation",
      "cancelled": false,
      "createdAt": "2026-10-18T09:12:00Z"
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalItems": 1
}
```

### `POST /reservations` — 201

`Location: /reservations/89`

For a loan, the reservation type comes from the item's mode.

```json
{
  "id": 89,
  "itemId": 302,
  "requesterId": 13,
  "type": "loan",
  "message": "For a weekend in Brittany.",
  "startDate": "2026-11-07",
  "endDate": "2026-11-09",
  "cancelled": false,
  "createdAt": "2026-10-25T11:00:00Z"
}
```

### `GET /reservations/{id}` — 200

Same shape as the `POST /reservations` response.

### `POST /reservations/{id}/cancellation` — 201

`Location: /reservations/89/cancellation`

```json
{
  "reservationId": 89,
  "cancelledBy": 13,
  "reason": "Weekend postponed.",
  "date": "2026-10-28T08:00:00Z"
}
```

Cancellation by the expiration job: `"cancelledBy": null` and `"reason": "expired"`.

### `GET /reservations/{id}/cancellation` — 200

Same shape as the `POST /reservations/{id}/cancellation` response.

## Exchanges

### `GET /exchanges?status=suggested` — 200

```json
{
  "data": [
    {
      "id": 501,
      "status": "suggested",
      "participants": [
        { "userId": 12, "givesItemId": 310, "receivesItemId": 320 },
        { "userId": 13, "givesItemId": 320, "receivesItemId": 310 }
      ],
      "createdAt": "2026-11-02T06:00:00Z"
    }
  ],
  "page": 1,
  "pageSize": 20,
  "totalItems": 1
}
```

### `POST /exchanges` — 201

`Location: /exchanges/501`

Same shape as an element of `GET /exchanges`.

### `GET /exchanges/{id}` — 200

The exchange also shows, for each participant, whether they have already accepted.

```json
{
  "id": 501,
  "status": "suggested",
  "participants": [
    { "userId": 12, "givesItemId": 310, "receivesItemId": 320, "accepted": true },
    { "userId": 13, "givesItemId": 320, "receivesItemId": 310, "accepted": false }
  ],
  "createdAt": "2026-11-02T06:00:00Z"
}
```

### `GET /exchanges/{id}/acceptances` — 200

```json
[
  { "userId": 12, "date": "2026-11-02T19:45:00Z" }
]
```

### `POST /exchanges/{id}/acceptances` — 201

When this acceptance is the last one, the response shows that the exchange is concluded.

```json
{ "userId": 13, "date": "2026-11-03T07:10:00Z", "exchangeStatus": "completed" }
```

### `POST /exchanges/{id}/cancellation` — 201

`Location: /exchanges/501/cancellation`

```json
{
  "exchangeId": 501,
  "cancelledBy": 13,
  "reason": "Not interested in the item offered.",
  "date": "2026-11-02T21:00:00Z"
}
```

### `GET /exchanges/{id}/cancellation` — 200

Same shape as the `POST /exchanges/{id}/cancellation` response.

## Error examples (problem details)

### `409` — item unavailable (`POST /reservations`)

```json
{
  "type": "/problems/item-unavailable",
  "title": "Item unavailable",
  "status": 409,
  "detail": "Item 301 is already reserved.",
  "instance": "/reservations"
}
```

### `422` — validation error (`POST /items`)

```json
{
  "type": "/problems/validation-error",
  "title": "Invalid request",
  "status": 422,
  "detail": "One or more fields are invalid.",
  "instance": "/items",
  "errors": {
    "mode": ["Allowed values: donation, loan, exchange."],
    "title": ["Title is required."]
  }
}
```

### `409` — exchange already accepted (`POST /exchanges/{id}/acceptances`)

```json
{
  "type": "/problems/already-accepted",
  "title": "Already accepted",
  "status": 409,
  "detail": "You have already accepted exchange 501.",
  "instance": "/exchanges/501/acceptances"
}
```
