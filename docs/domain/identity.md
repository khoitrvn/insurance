# Identity context

Status: **implemented** (`src/Services/IdentityApi`). This file describes the existing code.

## Responsibility

Manage users and roles, authenticate, issue JWTs. Other contexts never call Identity at runtime: they only read token claims.

## Ubiquitous language

| Term | Meaning | In code |
|---|---|---|
| User | A login account | `AppUser` (extends `IdentityUser`) |
| Member | A person's identity across the whole system | `AppUser.MemberId` (Guid), claim `member_id` |
| Role | Permission group: Admin, Underwriter, Member | `Roles.cs` |

## Rules

- Email is unique (`RequireUniqueEmail`). Passwords are at least 6 characters.
- Each user has exactly one role (changing role removes the old one, then assigns the new one).
- `MemberId` is generated once when the user is created and never changes. **Other contexts reference people by `member_id`, not `sub`.**
- Only Admin can list users, create users and change roles.

## JWT

HS256, issuer and audience `insurance`, expires after 8 hours, signed with `Jwt:Key` (passed in by AppHost as `Jwt__Key`).
Claims use short names (`MapInboundClaims = false`): `sub` (user id), `email`, `member_id`, `role`.
Code: `TokenService.cs`, `src/ServiceDefaults/JwtExtensions.cs`.

## API

| Method | Path | Access |
|---|---|---|
| POST | `/api/identity/login` | Anyone |
| GET | `/api/identity/me` | Authenticated |
| GET | `/api/identity/users` | Admin |
| POST | `/api/identity/users` | Admin |
| PUT | `/api/identity/users/{id}/role` | Admin |

## Events

None published yet. One may be needed later, e.g. `identity.user-created` if another context needs to know about new members.

## Storage

Postgres `identitydb`, ASP.NET Core Identity schema. Uses `EnsureCreated` (no migrations yet). `DbSeeder.cs` seeds 3 roles and 3 dev accounts.
