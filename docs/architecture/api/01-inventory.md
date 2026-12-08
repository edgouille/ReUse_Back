# ReUse — API resource inventory

> Step 1 of the ReUse REST API design. ReUse is a collaborative platform for giving, lending and exchanging items.
> This document lists **what the API handles**, **who owns what** and **who accesses it**. It does not describe HTTP methods, request bodies or status codes: those belong to step 3.

## Inventory

| Question | At ReUse |
|---|---|
| **What things do we handle?** | - **User**: a person registered on the platform.<br>- **Item**: the good offered on the platform; it also carries its availability and its mode (donation, loan or exchange).<br>- **Reservation**: a user's request to obtain an item as a **donation** or a **loan**.<br>- **Exchange**: the transaction that brings together several participants swapping items.<br>- **Item passport**: the item's history, which follows it throughout its life.<br>- **Wish**: an item a user is looking for. |
| **Which business actions become resources?** | - **Cancellation of a reservation**<br>- **Acceptance of an exchange** by a participant<br>- **Cancellation of an exchange**<br>- **Ownership transfer** of an item |
| **Who owns what?** | - An **item** belongs to a **user** (its owner).<br>- A **reservation** concerns **one item** and **one requester**.<br>- An **exchange** groups **several participants**; each one is linked to **the item they give** and **the item they receive**.<br>- A **wish** belongs to a **user**.<br>- The **passport** belongs to the **item**, not to its owner: it survives changes of ownership. |
| **Who accesses it?** | - **Visitor**: a person who is not signed in.<br>- **Member**: a signed-in user.<br>- **Item owner**.<br>- **Reservation requester**.<br>- **Exchange participant**.<br>- **Administrator / moderator**.<br>- **System**: the suggestion engine and the expiration job. |

## Main relationships between resources

| Resource | Relationship | Related resource | Cardinality |
|---|---|---|---|
| User | owns | Item | 1 user → 0..n items |
| User | expresses | Wish | 1 user → 0..n wishes |
| User | requests (as requester) | Reservation | 1 user → 0..n reservations |
| User | takes part in | Exchange | 1 user → 0..n exchanges |
| Item | has | Passport | 1 item → 1 passport |
| Item | is the subject of | Reservation | 1 item → 0..n reservations |
| Item | is given or received in | Exchange | 1 item → 0..n exchanges (over its lifetime) |
| Item | changes owner through | Ownership transfer | 1 item → 0..n transfers |
| Reservation | can be closed by | Cancellation | 1 reservation → 0..1 cancellation |
| Exchange | groups | Participant (user + item given + item received) | 1 exchange → 2..n participants |
| Exchange | receives | Acceptance | 1 exchange → 0..n acceptances (at most one per participant) |
| Exchange | can be closed by | Cancellation | 1 exchange → 0..1 cancellation |
