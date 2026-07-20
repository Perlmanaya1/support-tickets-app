## Parent PRD

`issues/prd.md`

## What to build

Bonus feature: gate ticket editing behind JWT-authenticated admin login. Ticket viewing and creation stay anonymous/public.

Backend: seed a single hardcoded admin credential (username + password hashed with `PasswordHasher<T>` or bcrypt, never plaintext) via configuration/User Secrets. Implement `POST /auth/login` validating against that credential and returning a JWT. Add `[Authorize]` to `PUT /tickets/{id}` (from `004-edit-ticket-status-resolution`).

Frontend: build the login screen (username/password, no register link/flow — deferred per PRD scope). Store the JWT in `localStorage`. Gate the status/resolution edit controls on the detail view so they only render/submit for a logged-in admin.

See PRD sections: "Authentication", "API surface" (`POST /auth/login`), "Frontend" (login screen), "Out of Scope" (no self-registration, no role-based auth beyond binary admin/anonymous).

## Acceptance criteria

- [ ] `POST /auth/login` returns a JWT for the correct seeded credential and rejects incorrect ones
- [ ] `PUT /tickets/{id}` returns 401/403 `ProblemDetails` without a valid JWT
- [ ] `GET /tickets`, `GET /tickets/{id}`, and `POST /tickets` remain accessible without auth
- [ ] Frontend login screen authenticates and stores the JWT; edit controls on the detail view are hidden/disabled for anonymous users and functional for a logged-in admin
- [ ] Admin password is never stored or logged in plaintext
- [ ] Backend unit tests in `AuthService`: valid credentials issue a token, invalid credentials are rejected

## Blocked by

- Blocked by `issues/004-edit-ticket-status-resolution.md`

## User stories addressed

- User story 12
- User story 13
