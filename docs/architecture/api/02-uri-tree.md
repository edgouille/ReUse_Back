# ReUse — URI tree

> Step 2 of the ReUse REST API design. Builds on the inventory ([01-inventory.md](01-inventory.md)).
> This document only sets the **shape of the URIs**. Methods, bodies, status codes and error codes belong to step 3.

## Tree rules

- Exactly **4 roots**: `/users`, `/items`, `/reservations`, `/exchanges`.
- **At most 2 levels** under a root: a collection, an identified element, then a sub-resource.
- **Plural** names for collections, **singular** for a single sub-resource (for example `passport`, `cancellation`).

## Tree

```text
/
├── users
│   └── {id}
│       └── wishes
├── items
│   └── {id}
│       ├── passport
│       └── transfers
├── reservations
│   └── {id}
│       └── cancellation
└── exchanges
    └── {id}
        ├── acceptances
        └── cancellation
```

## URI list

| URI | Resource |
|---|---|
| `/users` | The collection of users |
| `/users/{id}` | One user |
| `/users/{id}/wishes` | This user's wishes (items they are looking for) |
| `/items` | The collection of items, which also carry their availability and mode (donation, loan, exchange) |
| `/items/{id}` | One item |
| `/items/{id}/passport` | This item's passport (single) |
| `/items/{id}/transfers` | This item's ownership transfers |
| `/reservations` | The collection of reservations (donation or loan) |
| `/reservations/{id}` | One reservation |
| `/reservations/{id}/cancellation` | This reservation's cancellation (single) |
| `/exchanges` | The collection of exchanges, suggestions included |
| `/exchanges/{id}` | One exchange |
| `/exchanges/{id}/acceptances` | The acceptances of this exchange by its participants |
| `/exchanges/{id}/cancellation` | This exchange's cancellation (single) |

## Design choices

### The listing is merged into the item

There is no separate "listing" resource. An item's availability and how it is offered (donation, loan or exchange) are carried directly by the item. A separate resource would have required a fifth root, or an extra level under `/items/{id}`, for information that has no existence of its own without the item. Merging them keeps the tree to **4 roots** and shows in a single resource what is offered and on what terms.

### Business actions are resources, not verbs in the URL

Cancelling a reservation, accepting an exchange, cancelling an exchange and transferring ownership of an item are **business actions**. Rather than expressing them as verbs in the URL (such as `/reservations/{id}/cancel` or `/exchanges/{id}/accept`), each one is modelled as a **resource created with `POST`**:

- `/reservations/{id}/cancellation`: create the reservation's cancellation;
- `/exchanges/{id}/acceptances`: create a participant's acceptance;
- `/exchanges/{id}/cancellation`: create the exchange's cancellation;
- `/items/{id}/transfers`: create an ownership transfer.

This keeps URIs made of nouns only. The action also becomes a record that can be consulted: who cancelled, who accepted, when ownership changed.

The singular (`cancellation`) means a reservation or an exchange can only be cancelled once. The plural (`acceptances`, `transfers`) means there can be several: one acceptance per participant, several transfers over an item's lifetime.

### The passport sits under the item

The passport belongs to the item, not to its owner, since it survives changes of ownership. It is therefore placed under `/items/{id}/passport` and not under `/users/{id}`. As an item has a single passport, the sub-resource is singular. Since the item's identifier stays the same from one owner to the next, the passport URI stays the same for the item's whole life.

### Exchange suggestions go through `/exchanges`

Exchange suggestions are **produced by the suggestion engine**. They have no dedicated root: a suggestion is an exchange that its participants have not accepted yet. It is therefore read through `/exchanges`, with a **status filter** that tells suggestions apart from ongoing exchanges. This avoids a fifth root and a "suggestion → exchange" conversion: the same resource evolves as acceptances come in.

### Scope excluded for now

**Reports**, **moderation** and **communities** are not part of this tree. They can be added later without changing the existing structure, for example an item report under `/items/{id}/reports`.
