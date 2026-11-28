# Learning plan: DDD, microservices and trade-offs through this repo

Written 2026-11-28 to prepare for an interview on 2026-11-30 for a .NET Senior/Principal role
([job posting](https://careers.saigontechnology.com/job-detail/net-developer-seniorprincipal-5)).
Every lesson is tied to a hands-on exercise in this repository. Items marked *(guess)* are assumptions.

## 1. What the job asks for vs what the repo has

The role (lending platform, US clients) weighs three things: architecture design, **migrating a monolith to
microservices / event-driven**, and leading a team (70% coding, 30% research). The repo covers most of the
architecture side; the biggest gaps are **tests, SQL Server / EF Core performance, Azure and CI/CD**.

| Job requirement | Repo already has | Gap to prepare | Priority |
|---|---|---|---|
| Microservices / Event-Driven | 4 services, Dapr pub/sub over RabbitMQ, retry + DLQ verified | Outbox, saga, idempotency in real code | High |
| DDD | Bounded contexts, ubiquitous language, proposed aggregates in `docs/domain/` | No aggregate in code yet; open questions unanswered | High |
| Monolith → microservices migration | None (the repo started as microservices) | Strangler fig, splitting the DB, anti-corruption layer: theory mapped onto this repo | High |
| SQL Server, EF Core, performance | EF Core + Postgres (Identity, `EnsureCreated`) | Migrations, indexes, N+1, `AsNoTracking`, compiled queries, concurrency tokens | High |
| Unit/integration tests, TDD | No test project yet | TDD the aggregates; integration tests with Testcontainers / Aspire | High |
| ASP.NET Core Web API | Minimal APIs, JWT auth, YARP gateway | Versioning, ProblemDetails, validation | Medium |
| SOLID, design patterns | Implicit in the structure | Concrete examples from the repo to tell | Medium |
| Azure, cloud-native | Aspire (deployable to Azure Container Apps) | Map: RabbitMQ → Service Bus, Postgres → Azure SQL, secrets → Key Vault | Medium |
| CI/CD, Git, DevOps | Git | One build + test pipeline (GitHub Actions / Azure DevOps) | Medium |
| Angular | Angular 22 scaffold + proxy | Enough to talk about; not a priority this weekend | Low |
| JWT, OAuth2, OIDC (nice-to-have) | HS256 JWT validated per service, ADR 0003 | Why production should use RS256 / OIDC (Entra ID) | Medium |
| AI-assisted development (nice-to-have) | Working with Claude via `CLAUDE.md` + `docs/` | A concrete, controlled workflow to describe | Medium |

*(guess)* With a lending domain and a US team, expect a system design round (e.g. "design a loan application
flow") and scenario questions in English. Proposal → Underwriting → Policy has almost the same shape as
Loan application → Credit assessment → Loan contract, so every exercise below transfers directly.

## 2. Weekend schedule (Asia/Saigon time)

About 14 hours, 7 lessons. Each ends with something you can *say out loud in English*.
*(guess)* The interview is Monday afternoon; if it is in the morning, move lesson 7 to Sunday evening.

| When | Lesson | Outcome |
|---|---|---|
| Sat 19:00–21:30 | 1. Strategic DDD: answer the open questions | The 7 open questions answered in `docs/domain/*.md`; draw the context map from memory |
| Sun 08:30–10:30 | 2. Tactical DDD + TDD: the `Proposal` aggregate | Aggregate + 8–10 green unit tests, no Mongo/HTTP in the domain |
| Sun 10:45–12:00 | 3. Persistence: EF Core for `UwCase` | First migration, unique index on `ProposalId`, concurrency token |
| Sun 13:30–15:30 | 4. Event-driven: outbox + idempotent consumer | Submit → event reaches Underwriting; a duplicate does not open a second case |
| Sun 15:45–17:00 | 5. Monolith migration + Azure mapping | A one-page "how to split a lending monolith" you can tell in 3 minutes |
| Sun 19:30–21:00 | 6. Testing pyramid + CI | One integration test + a build/test workflow |
| Mon morning, 1 h | 7. Mock interview | Answer the 10+ questions in section 4 aloud, 2 minutes each |

Short on time: lessons 1, 2, 4 and 7 are mandatory; 3 and 6 can be read-and-explain only.

## 3. Lessons

Each lesson: **Understand** (concepts, ~15 min), **Do** (exercise in the repo), **Trade-off** (what you must be
able to argue), **Done when** (self-check).

### Lesson 1. Strategic DDD: boundaries first, code later

- **Understand:** bounded context, ubiquitous language, context map (upstream/downstream, customer-supplier,
  conformist, anti-corruption layer). Subdomains: core (Underwriting, the competitive edge), supporting
  (Proposal, Policy), generic (Identity, could be bought).
- **Do:** answer the 7 open questions in `docs/domain/proposal.md`, `underwriting.md`, `policy.md`.
  Suggested defaults *(guess, you decide)*: insured members can be relatives without an account; proposals are
  individual/family; **use an outbox**; only Accepted/Declined; automatic rule "age > 65 needs manual review";
  `Plan`/`SumInsured` travel in the `case-decided` payload; premiums out of scope.
- **Trade-off:** split contexts by *language and ownership*, not by tables. "Member" in Proposal (the insured
  person) differs from "User" in Identity: same person, different models.
- **Done when:** you can redraw the context map in 2 minutes and explain why Policy must not call back Proposal.

### Lesson 2. Tactical DDD + TDD: the `Proposal` aggregate

- **Understand:** entity vs value object, aggregate root, invariants, domain events. An aggregate is a
  **transactional consistency boundary**, not "a big object".
- **Do (TDD):** create `tests/ProposalApi.Domain.Tests` (xUnit). Write failing tests first: `Submit` with no
  members fails; editing after `Submitted` fails; `Withdraw` only from `Draft`; `Submit` raises a
  `ProposalSubmitted` domain event. Value objects: `SumInsured` (non-negative, with currency), `DateOfBirth`.
  The domain references no Mongo, Dapr or ASP.NET.
- **Trade-off:** rich domain model vs anemic model + services; small aggregates (scale, fewer conflicts) vs large
  ones (more invariants enforced together). Why `InsuredMember` is a child entity, not its own aggregate.
- **Done when:** 8–10 green tests, and the endpoint only calls `proposal.Submit()` and saves.

### Lesson 3. Persistence: EF Core for `UwCase` (covers the SQL Server gap)

- **Understand:** repository vs using `DbContext` directly, owned types for value objects, migrations, optimistic
  concurrency (`rowversion` on SQL Server, `xmin` on Postgres).
- **Do:** model `UwCase` + `Items`, first migration (drop `EnsureCreated`), unique index on `ProposalId`, an
  `Open` list query with `AsNoTracking` + projection. Turn on SQL logging to see N+1 when `Include` is missing.
- **Trade-off:** EF Core vs Dapper for heavy reads; indexes speed reads but slow writes; Mongo (Proposal) vs SQL
  (Underwriting): polyglot persistence has an operational cost.
- **Done when:** you can name 5 ways to speed up EF Core and what each one costs.

### Lesson 4. Event-driven: outbox, idempotency, eventual consistency

- **Understand:** the dual-write problem (DB saved, publish failed), transactional outbox, at-least-once
  delivery, idempotent consumers, DLQ, choreography vs orchestration (saga).
- **Do:** `Submit` writes the document and an outbox record in one Mongo write (embedding it in the document is
  simplest); a `BackgroundService` publishes through Dapr and marks it sent. Underwriting: unique `ProposalId`,
  catch the duplicate-key error and return 200. Test by sending the same event twice.
- **Trade-off:** hand-written outbox vs a library (MassTransit, Wolverine, Dapr outbox); choreography is simple
  but hides the overall flow, orchestration is easier to follow but creates a central service. Event-carried
  state transfer: bigger payloads, independent consumers.
- **Done when:** you can walk through "what happens if RabbitMQ is down exactly at submit" end to end.

### Lesson 5. Splitting a monolith + moving to Azure (the core of this job)

- **Understand:** strangler fig (a gateway in front, move one route at a time), split by bounded context, split
  the database last (shared DB → views/sync → own DB), anti-corruption layer, change data capture. A modular
  monolith is a valid intermediate step.
- **Do (on paper, no code):** pretend this insurance system was a SQL Server monolith. Write a 4-step plan using
  your YARP gateway as the strangler facade. Map to Azure: Aspire → Azure Container Apps, RabbitMQ → Azure
  Service Bus (only the Dapr component changes), Postgres → Azure SQL, user-secrets → Key Vault + Managed
  Identity, HS256 JWT → Entra ID / OIDC.
- **Trade-off:** microservices are not free: network calls, distributed tracing, eventual consistency, many
  pipelines. When **not** to split: small team, unclear domain.
- **Done when:** you can talk for 3 minutes in English on "How would you migrate a lending monolith".

### Lesson 6. Testing pyramid + CI

- **Understand:** unit tests (domain, fast), integration tests (real DB via Testcontainers or
  `Aspire.Hosting.Testing`), contract tests for event payloads, few E2E tests.
- **Do:** one integration test for `POST /api/proposals/{id}/submit`; one GitHub Actions workflow running
  `dotnet build` + `dotnet test`.
- **Trade-off:** mocking the DB is fast but hides SQL bugs; integration tests are slower but trustworthy. TDD
  fits domain logic best, glue code least.
- **Done when:** you can explain what you test at which layer, and why.

### Lesson 7. Mock interview

- Answer the questions in section 4 aloud, in English, timed. Claude can play the interviewer and dig deeper.
- Prepare 2 STAR stories: a hard debugging case (e.g. the 307 from `UseHttpsRedirection` dropping the
  `Authorization` header, recorded in `docs/troubleshooting.md`), and a time you mentored or made a technical
  decision.

## 4. Interview talking points

Answer frame for any trade-off question: **context → option A vs B → what I chose and why → what it costs →
when I would change my mind.** The questions are guesses based on the job description.

| # | Likely question | Your anchor from the repo | Key trade-off to say out loud |
|---|---|---|---|
| 1 | How do you find bounded contexts? | Proposal / Underwriting / Policy split by language and owner; "member" means different things in each | Too many contexts = chatty services; too few = a big ball of mud |
| 2 | What is an aggregate and how big should it be? | `Proposal` with embedded `InsuredMember`, one Mongo document | Small aggregates scale and conflict less; invariants across aggregates become eventual |
| 3 | How do you keep data consistent across services? | Database per service (ADR 0001), events, no cross-service transactions | Eventual consistency and sagas instead of 2PC; the UI must show "pending" states |
| 4 | What if the DB write succeeds but publishing fails? | Transactional outbox in `Submit` (lesson 4) | Extra table and a relay process vs lost events |
| 5 | Messages are delivered twice. Now what? | Unique `ProposalId` on `UwCase`, return 200 on duplicate; Dapr retry 3x then DLQ (ADR 0002) | Idempotency costs a lookup or a unique key, but retries become safe |
| 6 | Sync vs async between services? | Pub/sub by default, service invocation only for a real immediate answer | Async decouples and survives outages; sync is simpler to reason about and debug |
| 7 | How would you migrate our lending monolith? | YARP gateway as the strangler facade, extract one context at a time, data last | Modular monolith first if the domain is unclear; never a big-bang rewrite |
| 8 | How do you secure user and service-to-service auth? | Every service validates the JWT itself (ADR 0003) | HS256 shared key is simple but any service can mint tokens; production: RS256 / OIDC via Entra ID |
| 9 | EF Core is slow. What do you check? | Identity on EF Core; `UwCase` queries in lesson 3 | `AsNoTracking`, projections, indexes, split queries, compiled queries, Dapper for hot reads; measure first |
| 10 | How do you test a microservice system? | Domain unit tests (TDD), integration tests with a real DB, contract tests for event payloads | The pyramid: many fast tests, few slow ones; mocks hide SQL bugs |
| 11 | Why Dapr? Would you use it again? | Broker swap is a YAML change; a sidecar on every service | Portability and less plumbing vs one more runtime to operate and debug |
| 12 | When should you NOT use microservices? | You chose them to learn, and you say so honestly | Small team, unclear domain, no DevOps maturity → modular monolith |

Suggested 30-second opener: *"I've been building an insurance back office as microservices on .NET 10 with
Aspire, Dapr and RabbitMQ. It has the same shape as a lending flow: an application, a risk assessment, then a
contract. It taught me where DDD boundaries go, and how to handle the hard parts of event-driven design, like
duplicate messages and the dual-write problem."*

For a Principal role they will listen for **people**: ADRs so the whole team understands decisions, coding
standards, reviews, and how you report risk to US product owners. Mention `docs/adr/`.

## 5. Using AI effectively (and how to talk about it)

Main rule: **you decide the design, AI speeds up the execution, tests are the referee.**

1. **Give AI context instead of letting it guess.** `CLAUDE.md` + `docs/` + ADRs do exactly this; the "never do"
   rules stop it from re-adding `UseHttpsRedirection`.
2. **Use AI to challenge a design before coding.** Example prompt: "Here is my aggregate design. List the
   invariants it fails to protect and the race conditions." Answer it yourself first, then read the AI's answer.
3. **TDD with AI:** you write the tests (the spec), AI writes code to make them pass. If it writes both, it will
   test exactly what it got wrong.
4. **Small steps, check each one.** One aggregate or one endpoint at a time; read the diff, run the tests.
5. **Record lessons in the repo.** Every real mistake (yours or the AI's) becomes a line in
   `docs/troubleshooting.md` or an ADR.
6. **Know when not to trust it:** package versions (e.g. the ASP.NET Core 11.x trap), new Aspire 17 APIs,
   security. Verify against official docs or the build.

Sample answer to "How do you use AI in your work?": *"I treat it like a fast junior pair. I keep a CLAUDE.md and
ADRs in the repo so it works inside our rules, I write the tests as the spec, and I review every diff. It's great
for scaffolding, refactoring and challenging my designs; I don't delegate architecture decisions or security to
it, and I verify versions and APIs against the docs."*
