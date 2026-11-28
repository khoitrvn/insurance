# Setup and running

## One-time machine setup

1. .NET SDK with `net10.0` support.
2. Docker Desktop, in the Running state.
3. Node.js and Angular CLI: `npm i -g @angular/cli`.
4. Aspire CLI: `Invoke-Expression "& { $(Invoke-RestMethod https://aspire.dev/install.ps1) }"`, open a new terminal, check with `aspire --version`.
5. Dapr CLI, with the folder containing `dapr.exe` on PATH.
6. `dapr init` (Docker must be running). This is the step most often missed: without it every sidecar dies because `daprd.exe` is not found. Check: `dapr --version` shows both the CLI and the Runtime version.

Set the JWT secret (once):
```
dotnet user-secrets set "Parameters:jwt-key" "<random string, 32+ characters>" --project src/AppHost
```

`init.ps1` is the scaffolding script for the solution (safe to re-run). It is only needed to rebuild the solution from scratch.

## Running

```
aspire run          # from the repo root, runs the whole system
dotnet build src/AppHost
cd web; npm start   # Angular only
cd web; npm test    # Angular tests (Vitest)
```

Infrastructure containers use `ContainerLifetime.Persistent`, so they keep running after Ctrl+C. Stop them with `docker stop`.

Checks after starting: containers pg, mongo and rabbit are Running; the 4 services and the Gateway are Running, each service with a Dapr sidecar (may be under hidden resources in the dashboard); sidecar logs show no RabbitMQ connection errors.

## Ports

| Component | Port |
|---|---|
| Gateway | 5080 (fixed in `src/Gateway/Properties/launchSettings.json`, not in AppHost) |
| Angular | 4200 (proxies `/api` → 5080 via `web/proxy.conf.json`) |
| Postgres / pgAdmin | 5432 / 5050 |
| MongoDB / Mongo Express | 27017 / 8081 |
| RabbitMQ / Management | 5672 / 15672 (guest/guest) |

## Dev accounts

Created by `src/Services/IdentityApi/DbSeeder.cs`. Development only.

| Email | Password | Role |
|---|---|---|
| admin@insurance.local | Admin@123 | Admin |
| uw@insurance.local | Uw@12345 | Underwriter |
| member@insurance.local | Member@123 | Member |

## Quick checks

Always test through the Gateway (5080), not the services directly.
- `test-identity-service.ps1`: login, `/me`, user list, Forbidden and Unauthorized cases.
- `test-auth.ps1`: authorization checks on proposals, uw-cases, policies.
- Pub/sub: `curl -X POST http://localhost:5080/api/proposals/test-publish`, then check the underwriting log for `UW received event`.
