# Policy context

Status: **no business code yet.** Everything below is a **design proposal**.

## Responsibility

Issue and manage insurance policies for each accepted member.

## Ubiquitous language

| Term | Meaning |
|---|---|
| Policy | The insurance contract of one member |
| Policy number | The user-facing contract number (distinct from the technical `Id`) |
| Issue | Create a policy after underwriting accepts the member |

## Aggregate (proposed)

**Policy** (aggregate root, Postgres table)
- `Id`, `PolicyNumber` (unique), `MemberId`, `ProposalId`, `Plan`, `SumInsured`, `EffectiveDate`, `ExpiryDate`, `Status`

States:
```
Active ──expires──▶ Expired
   └──cancel──▶ Cancelled
```

## Rules (proposed)

- Each member Accepted in a proposal gets exactly one policy. Unique (`ProposalId`, `MemberId`) to deduplicate events.
- A member sees only their own policies (compared against `member_id` in the token). Admin sees all.
- A policy is not edited after issue; changes are a separate process (endorsement), out of scope for now.

## Events

| Direction | Event | When |
|---|---|---|
| Consume | `underwriting.case-decided` | Issue policies for Accepted members |
| Publish | `policy.issued` | Each policy is issued |

Payload details: [../events.md](../events.md).

## API (proposed)

| Method | Path | Access |
|---|---|---|
| GET | `/api/policies/mine` | Member |
| GET | `/api/policies/{id}` | Policy owner or Admin |
| GET | `/api/policies` | Admin |
| POST | `/api/policies/{id}/cancel` | Admin |

## Storage

Postgres `policydb`, EF Core.

## Open questions

1. Policy needs `Plan` and `SumInsured` from the proposal: carried in the `underwriting.case-decided` payload, or should Policy also consume `proposal.uw-requested`?
2. Are premiums and payments in scope, or outside this learning project?
