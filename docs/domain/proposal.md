# Proposal context

Status: **no business code yet.** Everything below is a **design proposal** to confirm or change before coding. "Open questions" are decisions for the owner.

## Responsibility

Take in insurance proposals with their list of insured members, up to sending them to underwriting.

## Ubiquitous language

| Term | Meaning |
|---|---|
| Proposal | An application for insurance created by a member |
| Proposer | The member who created the proposal (from the `member_id` claim) |
| Insured member | A person to be insured under the proposal |
| Submit | Send the proposal to underwriting; it can no longer be edited afterwards |

## Aggregate (proposed)

**Proposal** (aggregate root, one MongoDB document)
- `Id`, `ProposerMemberId`, `Status`, `CreatedAt`, `SubmittedAt`
- `Members`: list of `InsuredMember` (child entity): `MemberId` or personal details, full name, date of birth, `Plan`, `SumInsured`

States:
```
Draft ──submit──▶ Submitted ──(UW picks up)──▶ UnderReview ──(decision)──▶ Completed
  │
  └──withdraw──▶ Withdrawn
```

## Rules (proposed)

- Editable only in `Draft`. All changes go through aggregate methods, never by setting fields directly.
- Submit requires at least one insured member, each with all required details.
- Only the proposer (or Admin) can view and edit their proposal.
- Submit saves the document and publishes the event as one logical operation (consider an outbox, see open questions).

## Events

| Direction | Event | When |
|---|---|---|
| Publish | `proposal.uw-requested` | The proposal is submitted |
| Consume | `underwriting.case-decided` | To move the proposal to `Completed` |

Payload details: [../events.md](../events.md).

## API (proposed)

| Method | Path | Access |
|---|---|---|
| POST | `/api/proposals` | Member |
| GET | `/api/proposals/mine` | Member |
| GET | `/api/proposals/{id}` | Proposer or Admin |
| POST | `/api/proposals/{id}/members` | Proposer, while `Draft` |
| DELETE | `/api/proposals/{id}/members/{memberId}` | Proposer, while `Draft` |
| POST | `/api/proposals/{id}/submit` | Proposer |
| POST | `/api/proposals/{id}/withdraw` | Proposer, while `Draft` |

## Storage

MongoDB `proposaldb`, collection `proposals`, one document per proposal (the member list is embedded). Why MongoDB: [../adr/0004-proposal-mongodb.md](../adr/0004-proposal-mongodb.md).

## Open questions

1. Is every insured member an existing user (with a `member_id`), or can it be a relative without an account?
2. Is a proposal individual/family, or a group policy (a company insuring its employees)?
3. Is an outbox needed to guarantee "saved means published", or is that risk acceptable for a learning project?
