# 0004. Proposal uses MongoDB

Status: Accepted (the reasoning is inferred from the design and needs confirmation)

## Context
A proposal is an aggregate made of the application and its list of insured members, always read and written together. Member details may vary by plan.

## Decision
ProposalApi stores each proposal as one MongoDB document (`proposaldb`) with the member list embedded. The other contexts use Postgres.

## Consequences
- One aggregate is one document: writing the whole aggregate is atomic, matching the DDD aggregate boundary.
- The member data shape can change without migrations.
- The system runs two kinds of database, which costs more to operate but is a chance to learn polyglot persistence.
