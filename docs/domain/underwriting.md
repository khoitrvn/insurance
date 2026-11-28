# Underwriting context

Status: **no business code yet.** A test subscriber for `proposal.uw-requested` exists (it only logs). Everything below is a **design proposal**.

## Responsibility

Assess the risk of each insured member in a proposal and make a decision.

## Ubiquitous language

| Term | Meaning |
|---|---|
| UW case | Underwriting case, opened for one proposal |
| Underwriter | The person who assesses (role `Underwriter`) |
| Decision | The outcome for one insured member: Accepted or Declined |

## Aggregate (proposed)

**UwCase** (aggregate root, Postgres table)
- `Id`, `ProposalId` (**unique**, used to deduplicate events), `AssignedUnderwriterId`, `Status`, `OpenedAt`, `DecidedAt`
- `Items`: one row per insured member (`MemberId`, details needed for assessment, `Decision`, `Reason`)

States:
```
Open ──assign──▶ InReview ──decide (all members)──▶ Decided
```

## Rules (proposed)

- One UW case per proposal. Receiving the same event again (Dapr delivers at least once) is ignored and returns 200.
- Only Underwriter or Admin can view and work on cases.
- A case moves to `Decided` only when every member has a decision. A decline must include a reason.
- Data needed for assessment comes from the event payload (event-carried state transfer), never by calling back Proposal.

## Events

| Direction | Event | When |
|---|---|---|
| Consume | `proposal.uw-requested` | Open a UW case |
| Publish | `underwriting.case-decided` | The case moves to `Decided` |

Payload details: [../events.md](../events.md).

## API (proposed)

| Method | Path | Access |
|---|---|---|
| GET | `/api/uw-cases?status=Open` | Underwriter, Admin |
| GET | `/api/uw-cases/{id}` | Underwriter, Admin |
| POST | `/api/uw-cases/{id}/assign` | Underwriter (takes the case) |
| POST | `/api/uw-cases/{id}/items/{memberId}/decision` | Assigned underwriter |
| POST | `/api/uw-cases/{id}/complete` | Assigned underwriter |

Event endpoint: `POST /events/uw-requested` (with DLQ `/events/uw-requested-dlq`), already in `Program.cs`.

## Storage

Postgres `uwdb`, EF Core. Unique index on `ProposalId`.

## Open questions

1. Is an "accepted with conditions" decision needed (extra premium, exclusions), or only Accepted/Declined?
2. Are there automatic rules (e.g. age > 65 always needs manual review)?
