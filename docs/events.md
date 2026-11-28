# Event catalog

All events go through Dapr pub/sub, component `pubsub` (RabbitMQ). Dapr wraps payloads in CloudEvents (with `id`, `source`, `type`, `time`).

## Conventions

- Topic name: `<source-context>.<what-happened>`, lowercase, words joined by `-`, past tense or event noun. Example: `underwriting.case-decided`.
- Dead letter: `<topic>.dlq`; every subscriber has a DLQ endpoint that logs.
- Each event has its own C# record payload carrying enough data that the consumer never calls back the publisher (event-carried state transfer).
- Changing a payload: only add fields (never remove or change meaning). For a breaking change, create a new topic with a `.v2` suffix.
- Every handler must be **idempotent**: use a business unique key (e.g. `ProposalId`) to ignore duplicates.

How to write publishers and subscribers, retry and return codes: see the Pub/sub rules in `CLAUDE.md` and `dapr/components/resiliency.yaml`.

## End-to-end flow (proposed)

```
Member            Proposal                Underwriting               Policy
  │ submit ─────▶ Submitted
  │               └─ proposal.uw-requested ─▶ open UwCase (Open)
  │                                         underwriter decides
  │               Completed ◀─ underwriting.case-decided ─▶ issue Policy
  │                                                        └─ policy.issued
  │ view policy ────────────────────────────────────────────▶ /api/policies/mine
```

## Catalog

| Topic | Publisher | Subscribers | Status |
|---|---|---|---|
| `proposal.uw-requested` | Proposal | Underwriting | Tested with a minimal payload |
| `underwriting.case-decided` | Underwriting | Proposal, Policy | Proposed |
| `policy.issued` | Policy | (none yet; later maybe Notification) | Proposed |

### proposal.uw-requested

Currently `POST /api/proposals/test-publish` sends `{ ProposalId }`. Proposed payload:
```json
{
  "proposalId": "guid",
  "proposerMemberId": "guid",
  "submittedAt": "2026-11-28T09:00:00Z",
  "members": [
    { "memberId": "guid", "fullName": "string", "dateOfBirth": "1990-01-01", "plan": "string", "sumInsured": 100000000 }
  ]
}
```

### underwriting.case-decided

```json
{
  "caseId": "guid",
  "proposalId": "guid",
  "decidedAt": "2026-11-28T09:00:00Z",
  "decisions": [
    { "memberId": "guid", "decision": "Accepted | Declined", "reason": "string?", "plan": "string", "sumInsured": 100000000 }
  ]
}
```

### policy.issued

```json
{ "policyId": "guid", "policyNumber": "string", "memberId": "guid", "proposalId": "guid", "effectiveDate": "2026-12-01" }
```
