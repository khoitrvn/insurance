# Progress

Last updated: 2026-11-28.

## Done and verified

- Docker + Aspire run Postgres, MongoDB, RabbitMQ and the 4 services, each with a Dapr sidecar.
- Gateway (YARP) forwards the 4 prefixes on fixed port 5080. Angular calls `/api/...` through its proxy.
- Pub/sub proposal → underwriting over RabbitMQ, with retry (3 times, 5 seconds apart) and a dead letter topic.
- IdentityApi: login returns a JWT, `/me`, Admin can list and create users and change roles. Uses `EnsureCreated`, no migrations yet.
- ProposalApi, UnderwritingApi and PolicyApi validate the JWT themselves; authorization verified through the Gateway.

## Next

1. Settle the domain design for Proposal, Underwriting and Policy (the files in `docs/domain/` are proposals).
2. Move the `Roles` class into ServiceDefaults so all services share it (UnderwritingApi hardcodes the strings).
3. Build ProposalApi (MongoDB): create a proposal, add members, submit → publish an event.
4. Build UnderwritingApi: consume the event, open a UW case (deduplicated), underwriter decides → publish an event.
5. Build PolicyApi: consume the decision, issue policies to members, members view their own policies.
6. Angular: 4 pages (not started; the app is still the default CLI scaffold).
7. Add test projects (none yet).
8. Cleanup: remove `/ping`, `/secure-ping`, `POST /api/proposals/test-publish`, the Gateway's `/` "Hello World!", and the `*.http` files that still hold the `/weatherforecast` template.
9. Move IdentityApi to EF migrations once its schema starts changing.
