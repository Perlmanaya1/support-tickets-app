## Parent PRD

`issues/prd.md`

## What to build

Stand up the project skeleton and the first end-to-end vertical slice: creating a ticket.

Backend: add the ASP.NET Core Minimal API project to `MX_EX.slnx`, organized by folder (`Entities/`, `Dtos/`, `Services/`, `Data/`, `Endpoints/`) per the PRD's "Backend architecture" section. Implement the JSON repository (`Data/`) that reads/writes `dataset.json` in place (not a bin-output copy), guarded by a `SemaphoreSlim(1,1)` for concurrent-write safety. Implement `POST /tickets` (anonymous): validates the DTO (`name` 1-100 chars, `email` valid format, `description` 10-2000 chars), generates a server-side GUID `id` and `createdAt`/`updatedAt` timestamps, persists via the repository, and returns the created ticket. Add a named CORS policy (config-driven allowed origin, not `AllowAnyOrigin()`) and a global exception-handling middleware returning `ProblemDetails` for validation (400) and unhandled (500) errors.

Frontend: scaffold Vite + React + TypeScript, add a typed `api.ts` client (plain `fetch`), and build the "New Ticket" modal (Full Name, Email, Issue Description) that calls `POST /tickets` on submit.

See PRD sections: "Solution", "Data model (Ticket)", "Storage", "Backend architecture", "API surface" (`POST /tickets`), "Validation", "Frontend".

## Acceptance criteria

- [ ] `MX_EX.slnx` includes the backend project and it builds
- [ ] `POST /tickets` creates a ticket with server-generated `id`/`createdAt`/`updatedAt`, persists it to `dataset.json`, and returns it
- [ ] Invalid input (missing/short name, bad email, short description) returns a 400 `ProblemDetails` response
- [ ] Repository writes are serialized via `SemaphoreSlim` so concurrent `POST`s don't corrupt the file
- [ ] CORS policy allows the configured frontend dev origin only
- [ ] Frontend "New Ticket" modal submits to the real API and closes/confirms on success
- [ ] Backend unit tests: `TicketRepository` write-then-read round-trip against a temp JSON file, and a concurrent-write safety test

## Blocked by

None - can start immediately

## User stories addressed

- User story 1
- User story 20
- User story 21
- User story 22
- User story 23
- User story 24
- User story 25
