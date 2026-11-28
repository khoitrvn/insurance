# 0003. Each service validates the JWT with a shared key

Status: Accepted

## Context
Every service needs to know who is calling and with which role. Calling Identity on every request would add a synchronous dependency and a single point of failure.

## Decision
- IdentityApi issues HS256 JWTs. The key `Jwt:Key` is the AppHost user secret `Parameters:jwt-key`, passed to every service as `Jwt__Key`.
- Each service calls `builder.AddJwtAuth()` (ServiceDefaults) to validate tokens itself. The Gateway does not validate tokens; it only forwards.
- Claims use short names: `sub`, `email`, `member_id`, `role`.

## Consequences
- No runtime calls to Identity; if Identity is down, existing tokens keep working until they expire (8 hours).
- Tokens cannot be revoked immediately. A role change only takes effect in a new token.
- Every service holds the signing key, so any service could mint tokens. Acceptable for a learning project; a real system should use asymmetric keys (RS256) or an identity provider.
