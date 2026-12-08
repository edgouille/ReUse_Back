# ADR 0001 — MVP scope

- **Status:** Accepted
- **Date:** 2026-12-08 (open points resolved the same day)
- **Decision maker:** Edgar André

## Context

ReUse brings together three concepts: **Market** (giving and lending items), **Exchange** (direct and circular exchanges between several users) and **Passport** (identity and history of an item). Building all three in full is far beyond the time available.

Constraints that set the scope:

- **Time:** solo project, 5 to 10 hours per week. The application must be in production with real testers around April–May 2027, which leaves about 20 weeks, i.e. 100 to 200 hours in total. This budget is shared with the comparative studies, the scoping work and the POCs. It is an order of magnitude, to be refined by the bloc 1 estimate.
- **Certification:** the project must provide real evidence for blocs 2 and 4 (deployed application, issues actually encountered, fixes shipped through CI/CD, user feedback). The MVP must therefore be **usable by real testers**, not just demonstrable.
- **Technical challenge:** ReUse Exchange (graph, cycle detection, concurrency, atomic transaction) is what sets the project apart. It must be in the MVP.

## Decision

### In the MVP

| Area | Content |
|---|---|
| **Accounts** | Sign-up, sign-in and sign-out (`/sessions`), profile. Member and administrator roles, plus a system role for the engine and the expiration job. |
| **Items** | Publishing an item with its mode (donation, loan or exchange) and availability, photos, categories as a fixed list (read-only), simple search (text, category, mode). |
| **Donation** | Reservation request with a free-text message, owner decision (accept or decline), cancellation, then ownership transfer once the item has been handed over. |
| **Loan** | Reservation request with dates and a free-text message, owner decision, cancellation, then a **simple return**: the owner marks the item as returned. No late-return handling and no reminders. |
| **Exchange** | Members mark **explicit interests** on specific items ("I'd take this item in an exchange"). The engine searches this graph for direct and circular exchanges of **at most 3 participants** and creates suggestions. Each participant accepts or declines. The items involved are temporarily reserved, suggestions expire, and validation is atomic. |
| **Passport (light)** | Item identifier, QR code, anonymised owner history, ownership transfers. |
| **Handover** | A free-text message comes with the request. Once the reservation is accepted or the exchange validated, each party sees **the other party's account email**, with their consent. |
| **Notification** | An **email** for a new reservation request and for a new exchange suggestion. |

**Key business rule:** an exchange is validated only if every participant has accepted AND every item is still available.

### Out of the MVP (V2 or later)

- Messaging, in-app or real-time notifications.
- Ratings, communities, disputes, statistics, environmental impact.
- Reports and moderation (`/reports`).
- Geolocation (PostGIS, map, distance filter).
- Availability calendar (`/items/{id}/availabilities`): loan dates are carried by the reservation.
- Full passport: repairs (`/repairs`), documents (`/documents`), loan history.
- Late-return handling and reminders.
- Category administration (the list is fixed in the MVP).
- Wishes (`/users/{id}/wishes`): the exchange engine relies on explicit interests instead.

## Rationale for the key choices

### Loans stay in the MVP, with a simple return
ReUse presents itself as a platform to "give, lend, exchange". Dropping loans would weaken both the demonstration and the positioning. A simple return limits the cost to one extra state and one extra action (`/reservations/{id}/return`), without late-return handling.

- *Rejected alternative:* loans in V2. Cheaper, but "lend" disappears from the product.

### Explicit interests feed the exchange graph
An edge "A wants B's item" is created by a deliberate action of A on a specific item, so the graph is exact. Cycle detection can be tested with deterministic cases and is easy to explain to the jury.

- *Rejected alternative:* automatically matching free-text wishes against items. This produces false positives, requires a matching rule that is hard to justify, and lengthens testing.

### Contact details revealed after agreement, rather than messaging
Without any way to get in touch, testers could not hand items over. Full messaging would cost too much for the MVP. Revealing contact details only after agreement, and with the person's consent, limits the exposure of personal data (GDPR).

- *Rejected alternatives:* a free-text message only (no way to coordinate afterwards); minimal messaging (pulls part of V2 forward).

### Email notification
Exchange suggestions and temporary reservations expire. Without notification, they are likely to expire before testers see them, and Exchange would produce no real exchange to present.

### Wishes move to V2
With explicit interests, the engine no longer needs wishes. Keeping them would only be useful with a matching rule (for example an email alert per category), which costs design and testing time for a secondary feature.

- *Rejected alternatives:* a plain list of wishes with no matching (cheap but of little use); email alerts by category (useful but needs a matching rule and tests).

### Exchange cycles are limited to 3 participants
The engine detects direct exchanges (2 participants) and three-way exchanges (3 participants). Three reasons:

- **Algorithm cost:** searching for cycles of length ≤ k is a depth-bounded traversal whose cost grows very quickly with k. A small bound keeps detection fast and predictable.
- **Chance of success:** a k-participant cycle needs k acceptances before it expires. The longer the cycle, the less likely it is to be concluded.
- **Handover:** with 3 participants, each person hands an item to one person and receives one from another. Beyond that, organising handovers without messaging becomes hard.

Kidney exchange programmes, the classic real-world instance of this problem, also cap cycles at 2 or 3 participants for similar logistical reasons.

The limit is a parameter of the engine. The cycle-detection POC may confirm it or raise it based on measurements; any change will be recorded in a new ADR.

- *Rejected alternatives:* direct exchanges only (drops the "circular" core of the technical challenge); 4 participants (higher cost, four acceptances needed); deciding only after the POC (leaves the engine's design open).

### The account email is the contact revealed
Once a reservation is accepted or an exchange validated, each party sees the other's account email. It requires no additional personal data and has already been verified at sign-up. Consent is given at the moment the user accepts.

- *Rejected alternatives:* a contact chosen by the user, or an optional phone number (more convenient, but additional personal data to justify and manage under GDPR).

### No reports in the MVP
A deliberate choice to stay within budget. The administrator role makes it possible to remove problematic content manually during the test phase (see risks).

## Consequences

### On the API design (steps 1 to 3 to realign)
- **New resource:** exchange interests, for example `/items/{id}/interests`. It is not yet in the URI tree.
- **Confirmed resources:** `/sessions`, `/categories` (read-only), `/items/{id}/photos`, `/reservations/{id}/decision`, `/reservations/{id}/return`.
- **Resources removed from the MVP:** `/reports`, `/users/{id}/wishes`, `/items/{id}/availabilities`, `/items/{id}/repairs`, `/items/{id}/documents`.
- Docs `01` to `03` in `docs/architecture/api/` must be updated accordingly.

### On the technical side
- **Sending emails:** a sending service (SMTP or provider) must be chosen and added to a comparative study.
- **Photo storage:** a simple solution is enough for the MVP (disk or database). S3 is deferred.
- **Expiration job:** required, for suggestions and temporary reservations.

### On the schedule
The MVP remains ambitious for the budget. The delivery order must secure Exchange early: the cycle-detection POC and the concurrent-reservations POC come first.

## Risks

| Risk | Consequence | Mitigation |
|---|---|---|
| Time budget overrun | Incomplete MVP when the tester campaign starts | Build Exchange first; keep secondary features reducible (multiple photos, advanced search) |
| Few testers or items | The engine finds no real cycle | Recruit a close group of testers (classmates, friends and family); prepare a demo dataset, clearly labelled as such |
| Inappropriate content published with no reporting system | Moderation problem during the campaign | Administrator removes content manually; restricted tester group |
| Exposure of contact details | GDPR risk | Only the account email is revealed, after agreement and with explicit consent; to be detailed in the GDPR analysis |
| Cycle limit too low | Few exchanges found with a small tester group | Limit kept as an engine parameter; revisited with the POC measurements |
