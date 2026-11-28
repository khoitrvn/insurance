# Architecture

An insurance back office split into microservices by bounded context. Aspire orchestrates everything, Dapr connects the services, Docker runs the infrastructure.

## Context map

```
                 Angular (web, :4200)
                         │  /api/...
                         ▼
                 Gateway (YARP, :5080)
     ┌──────────────┬────┴─────────┬──────────────┐
     ▼              ▼              ▼              ▼
  Identity       Proposal     Underwriting      Policy
  (Postgres)     (MongoDB)     (Postgres)     (Postgres)
     │              │   event      ▲   event      ▲
     │ JWT          └──────────────┘──────────────┘
     ▼                 Dapr pub/sub (RabbitMQ)
 every service validates the JWT itself with a shared key
```

| Context | Project | Database | Gateway prefix | Responsibility | Details |
|---|---|---|---|---|---|
| Identity | `src/Services/IdentityApi` | Postgres `identitydb` | `/api/identity` | Users, roles, issuing JWTs | [domain/identity.md](domain/identity.md) |
| Proposal | `src/Services/ProposalApi` | MongoDB `proposaldb` | `/api/proposals` | Insurance proposals and their member lists | [domain/proposal.md](domain/proposal.md) |
| Underwriting | `src/Services/UnderwritingApi` | Postgres `uwdb` | `/api/uw-cases` | Underwriting (UW cases) and decisions | [domain/underwriting.md](domain/underwriting.md) |
| Policy | `src/Services/PolicyApi` | Postgres `policydb` | `/api/policies` | Policies per member | [domain/policy.md](domain/policy.md) |

Relationships between contexts (upstream → downstream):
- Identity → all: provides identity through the JWT (`member_id`, `role`). Other contexts store only `member_id` and never copy user data.
- Proposal → Underwriting: Proposal publishes an event, Underwriting opens a UW case.
- Underwriting → Policy: Underwriting publishes its decision, Policy issues policies.
- End-to-end flow and event catalog: [events.md](events.md).

## Principles

1. **Database per service.** No service reads another service's database ([ADR 0001](adr/0001-database-per-service.md)).
2. **Services talk only through Dapr.** Pub/sub for events (the default); service invocation only when a synchronous answer is truly needed ([ADR 0002](adr/0002-dapr-pubsub-rabbitmq.md)).
3. **All external requests go through the Gateway.** Each service serves only its own prefix. A new prefix needs a route and a cluster in `src/Gateway/appsettings.json`.
4. **Each service validates the JWT itself** with `builder.AddJwtAuth()` and never calls Identity ([ADR 0003](adr/0003-jwt-validated-per-service.md)).

## Key files

- `src/AppHost/AppHost.cs`: declares the containers (pg, mongo, rabbit), databases, the 4 services with Dapr sidecars, the Gateway and Angular. Resource names (`identity`, `proposal`, `underwriting`, `policy`) are the service discovery names the Gateway uses (`http://identity`, ...).
- `src/ServiceDefaults/Extensions.cs`: OpenTelemetry, health checks (`/health`, `/alive`), service discovery, HttpClient resilience.
- `src/ServiceDefaults/JwtExtensions.cs`: `AddJwtAuth()`, issuer/audience `insurance`.
- `src/Gateway/appsettings.json`: YARP routes.
- `dapr/components/pubsub.yaml`, `dapr/components/resiliency.yaml`: components shared by every sidecar.

## Service Program.cs skeleton

Fixed order: `AddServiceDefaults()` → `AddJwtAuth()` → register services (`AddDaprClient()`, DbContext, ...) → `Build()` → `MapDefaultEndpoints()` → `UseAuthentication()` → `UseAuthorization()` → endpoints. Minimal APIs, no controllers. Never add `UseHttpsRedirection()` (see [troubleshooting.md](troubleshooting.md)).
