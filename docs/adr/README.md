# Architecture Decision Records

Each significant design decision is one file `NNNN-short-name.md` with: Context, Decision, Consequences. Do not edit an accepted ADR; to change a decision, write a new ADR and mark the old one "Superseded by NNNN".

ADRs 0001 to 0004 were reconstructed from the existing code and design notes (2026-11-28). Any reasoning that is an assumption is marked as such; correct it if needed.

| No. | Decision | Status |
|---|---|---|
| [0001](0001-database-per-service.md) | One database per service | Accepted |
| [0002](0002-dapr-pubsub-rabbitmq.md) | Services communicate through Dapr, pub/sub over RabbitMQ | Accepted |
| [0003](0003-jwt-validated-per-service.md) | Each service validates the JWT with a shared key | Accepted |
| [0004](0004-proposal-mongodb.md) | Proposal uses MongoDB | Accepted (reasoning to be confirmed) |
