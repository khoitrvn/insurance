# CLAUDE.md

Guidance for Claude Code in this repository. Keep this file short; details live in `docs/` (written in Vietnamese).

## What this is

A learning project for **DDD + microservices + event-driven architecture**: an insurance back office split into
bounded contexts (Identity, Proposal, Underwriting, Policy). .NET 10, Aspire 17 orchestrates everything, Dapr connects
services (pub/sub over RabbitMQ), YARP gateway, Angular 22 frontend. Infrastructure, auth and pub/sub plumbing are done;
only Identity has business code. The owner is learning, so explain design choices briefly when making them.

## Read before working on...

| Task | Read |
|---|---|
| Anything cross-service, adding a service or route | `docs/architecture.md` |
| A specific context | `docs/domain/<identity|proposal|underwriting|policy>.md` |
| Publishing or consuming an event | `docs/events.md` |
| Running, ports, dev accounts | `docs/setup.md` |
| Something broke | `docs/troubleshooting.md` |
| Deciding what to do next | `docs/progress.md` |
| A design decision | `docs/adr/` (add a new ADR for any significant new decision) |

`docs/domain/proposal.md`, `underwriting.md`, `policy.md` are **proposals, not settled design**. Check their
"Câu hỏi mở" (open questions) with the owner before coding against them.

## Commands

```
aspire run                     # from repo root: runs containers, all services, sidecars, gateway, Angular
dotnet build src/AppHost       # build everything
cd web && npm test             # Angular tests (Vitest)
```
One-time: `dotnet user-secrets set "Parameters:jwt-key" "<32+ chars>" --project src/AppHost`, and `dapr init`.
Test through the gateway at `http://localhost:5080` (see `test-auth.ps1`), not services directly.

## Layout

```
src/AppHost/            Aspire: all resources, DBs, Dapr sidecars
src/ServiceDefaults/    Shared: telemetry, health, service discovery, AddJwtAuth()
src/Gateway/            YARP routes (appsettings.json)
src/Services/<X>Api/    One service per bounded context
dapr/components/        pubsub.yaml, resiliency.yaml (shared by all sidecars)
web/                    Angular app (still the CLI scaffold)
docs/                   Architecture, domain, events, ADRs, setup, troubleshooting, progress
```

## Rules

- **Bounded contexts stay separate.** Each service owns its database; never read another service's DB or share domain types
  across services. Cross-context communication goes through Dapr, preferring events over synchronous calls.
- **Reference people by `member_id`** (JWT claim), not `sub`. Claims are short names: `sub`, `email`, `member_id`, `role`.
- **Every service validates JWT itself** with `builder.AddJwtAuth()`; never call Identity to check a token.
- **Domain logic lives in aggregates.** State changes go through aggregate methods that enforce invariants; endpoints
  stay thin. Minimal APIs, no controllers.
- **Event handlers must be idempotent** (Dapr delivers at least once). Use a business unique key such as `ProposalId`.
  Return 200 = done, 404 = drop, 500 = retry (3x then `<topic>.dlq`).
- Topic names: `<source-context>.<what-happened>`, e.g. `underwriting.case-decided`. Payloads carry enough data that
  consumers never call back the publisher. Only add fields to an existing payload.
- New gateway prefix: add a route and cluster in `src/Gateway/appsettings.json`; cluster address = AppHost resource name.
- DB connection names must match AppHost (`AddNpgsqlDbContext<IdentityDb>("identitydb")` ↔ `pg.AddDatabase("identitydb")`).
- `Program.cs` order: `AddServiceDefaults()`, `AddJwtAuth()`, services, `Build()`, `MapDefaultEndpoints()`,
  `UseAuthentication()`, `UseAuthorization()`, endpoints.

## Never do (each one broke something before)

- `app.UseHttpsRedirection()` in any service: the 307 drops the `Authorization` header and breaks Dapr's http calls.
- ASP.NET Core packages above 10.0.x: pin `--version 10.0.0` (11.x is net11.0 only).
- `AddProject<Projects.X>` in AppHost: Aspire 17 uses `AddDotnetProject("name", "../path/X.csproj")`.
- Random DB passwords in AppHost: data volumes keep the old password.
- Non-English text in `.ps1` files: Windows PowerShell 5.1 misreads it.

After changing Dapr components, resiliency or subscriptions, restart `aspire run` (sidecars load them only at startup).

## Keeping docs current

When a milestone is verified, update `docs/progress.md`. When a domain design is settled or changes, update the matching
`docs/domain/*.md` and `docs/events.md` in the same change.

## Language

- Code, code comments, scripts (`.ps1`), commit messages: **English**.
- Docs in `docs/`: **Vietnamese** (the owner learns faster that way). Keep code identifiers, topic names and
  technical terms (aggregate, event, UW case...) in English inside the Vietnamese text.
- This CLAUDE.md: English.
