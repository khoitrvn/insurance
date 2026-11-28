# 0001. One database per service

Status: Accepted

## Context
The goal is to learn microservices with DDD: each bounded context must own its data model and be deployable independently.

## Decision
Each service owns its own database: `identitydb`, `uwdb`, `policydb` (Postgres), `proposaldb` (MongoDB), declared in `src/AppHost/AppHost.cs`. No service reads or writes another service's database, even when they share a Postgres server.

## Consequences
- Data needed from another context arrives through events (kept as a local copy) or through Dapr service invocation.
- No cross-service transactions; consistency is eventual.
- Reports spanning several contexts need their own read model.
