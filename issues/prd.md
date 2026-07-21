# PRD: Smart Customer Support Ticket System

## Problem Statement

This is a take-home full-stack exercise. Customers need a way to file support tickets and check on their status, and an admin needs a way to review, triage, and resolve those tickets. There is no existing system — everything (data model, backend, frontend) is being built from scratch, seeded from a provided `dataset.json` sample of five tickets and three UI mockups (`login.png`, `new-ticket.png`, `ticket-manage.png`).

The evaluator is grading on functionality, code quality, architecture (clean separation of frontend/backend/services), UI/UX, and bonus feature completeness (auth, AI summary, email).

## Solution

Build a two-screen customer-facing ticket system (table view + detail view by unique ID) backed by an ASP.NET Core Minimal API that persists tickets to a JSON file on the server side only. Ship the core flow first (create/view/edit tickets, no auth), then layer on all four bonus features incrementally: JWT-based admin authentication, AI-generated issue summaries (Gemini), simulated email notifications (console mock, later real Gmail SMTP), and a polished, consistent UI (Tailwind, blue accent) — plus an image-upload capability implied by the provided dataset schema (`imageUrl` field) even though it isn't spelled out in the written requirements.

## User Stories

1. As a customer, I want to submit a new support ticket with my name, email, and a description of my issue, so that I can get help.
2. As a customer, I want to optionally attach a photo to my ticket, so that I can show the admin what's wrong.
3. As a customer, I want to receive a simulated confirmation email with a tracking link after submitting a ticket, so that I can check on it later.
4. As a customer, I want to view a table of all tickets, so that I can see the general state of support requests.
5. As a customer, I want to filter the ticket table by status, so that I can find tickets in a particular state.
6. As a customer, I want to search tickets by name or description text, so that I can find a specific ticket quickly.
7. As a customer, I want to page through the ticket table, so that the list stays usable as it grows.
8. As a customer, I want to click into a ticket and view it at a stable URL (`/tickets/{id}`), so that I can bookmark or share my tracking link.
9. As a customer, I want to see my ticket's full description, current status, resolution text, and AI-generated summary (if available), so that I understand where things stand.
10. As a customer, I want to receive a simulated email whenever my ticket's status changes, so that I stay informed without checking manually.
11. As a customer, I want to receive a simulated email whenever the resolution text on my ticket changes, so that I know when there's an update.
12. As an admin, I want to log in with a username and password, so that I can access ticket-editing capabilities.
13. As an admin, I want my session to be authenticated via a JWT, so that edit actions are properly authorized.
14. As an admin, I want to change a ticket's status from a dropdown, so that I can reflect its real-world progress.
15. As an admin, I want to add or edit the resolution text on a ticket, so that I can document how it was solved.
16. As an admin, I want to save status and resolution changes together in one action, so that the editing flow is simple.
17. As an admin, I want status transitions to be unrestricted (any status to any status), so that I can reopen or correct tickets freely.
18. As an admin (or anyone), I want a short AI-generated summary to be attached to a ticket automatically when it's created, so that I can triage tickets faster without reading full descriptions.
19. As a developer/evaluator, I want ticket creation to succeed even if the AI summarization call fails or times out, so that a third-party outage never blocks core functionality.
20. As a developer/evaluator, I want all persistence to happen server-side against a JSON file, with the frontend talking only to the API, so that the architecture matches the stated requirement.
21. As a developer/evaluator, I want concurrent writes to the JSON file to be safe, so that simultaneous requests can't corrupt ticket data.
22. As a developer/evaluator, I want clear separation of Entities, DTOs, and Services in the backend, so that the codebase demonstrates clean architecture.
23. As a developer/evaluator, I want consistent, structured error responses (`ProblemDetails`) across the API, so that the frontend has one error-handling code path.
24. As a developer/evaluator, I want secrets (JWT key, Gemini key, Gmail credentials) kept out of source control, so that the repo is safe to share publicly.
25. As a developer/evaluator, I want a documented, reproducible way to configure required secrets, so that the project runs after a fresh clone.
26. As a developer/evaluator, I want a small suite of backend unit tests around the service layer, so that core business logic (filtering, pagination, change-detection) is verified independent of the UI.

## Implementation Decisions

### Scope & sequencing
- Build order: (1) backend core (entities/DTOs, JSON repository, tickets endpoints, CORS, validation, error handling) with everything open/no auth, (2) frontend core (table, new-ticket flow, detail/edit view) wired to the real backend, (3) JWT auth, (4) email (console mock, wired to all three trigger points), (5) AI summary (Gemini), (6) image upload + Gmail SMTP swap + final UI pass. The app is fully demoable after step 2; each bonus is additive and independently droppable if time runs short.
- User registration/sign-up (present in the login mockup) is explicitly deferred — only a single pre-seeded admin account ships in this PRD's scope. Revisit only if time remains after all four bonuses.

### Data model (Ticket)
Fields, matching the provided `dataset.json` exactly: `id` (GUID, server-generated), `name`, `email`, `description`, `summary` (nullable, AI-generated), `imageUrl` (nullable, relative path), `status`, `resolution` (nullable/empty string), `createdAt`, `updatedAt` (both server-set timestamps).
- Status values are fixed to the vocabulary already present in the dataset: `New`, `In Progress`, `Resolved`, `Closed`.
- Status transitions are free-form — no enforced state machine.

### Storage
- `dataset.json` is the seed/source of truth, read/written by a single repository component, guarded by a `SemaphoreSlim(1,1)` to serialize concurrent access.
- The service resolves the file's path so that writes during local development hit the actual source file, not a bin-output copy that resets on rebuild.

### Backend architecture
- Single ASP.NET Core Minimal API project (not multiple class libraries), organized by folder: `Entities/`, `Dtos/`, `Services/` (with interfaces for DI), `Data/` (JSON repository), `Endpoints/` (route groups by feature: Tickets, Auth).
- All error responses use `ProblemDetails` uniformly: 400 for validation, 401/403 for auth, 404 for unknown ticket ID, 500 via a global exception-handling middleware (no stack traces leaked).
- CORS: named policy, config-driven allowed origin (the Vite dev origin), not `AllowAnyOrigin()`.

### API surface
- `GET /tickets?status=&search=&page=&pageSize=` — server-side filter (status + name/description text search) and pagination, applied filter → count → paginate. Response shape: `{ items, totalCount, page, pageSize }`. Default `pageSize` 10.
- `GET /tickets/{id}` — 404 if not found.
- `POST /tickets` — anonymous; creates ticket, triggers AI summary (sync, best-effort) and creation email.
- `PUT /tickets/{id}` — `[Authorize]`; accepts `{ status, resolution }` in one combined update. Compares each field independently against the stored value; fires a status-change email and/or resolution-change email only when that specific field actually changed.
- `POST /auth/login` — validates against the single seeded admin credential, returns a JWT.

### Validation
- Data-annotation-based on DTOs: `name` required, 1–100 chars; `email` required, valid format; `description` required, 10–2000 chars.
- Image upload (optional): whitelist `.jpg/.jpeg/.png/.webp`, 5MB max, rejected with 400 before touching disk.

### Image upload
- Stored under `wwwroot/uploads/{ticketId}{extension}`, served via static file middleware. Relative path stored in `imageUrl`, matching the dataset's existing convention. Not required for core ticket lifecycle — all core operations work fine with `imageUrl: null`.

### Authentication
- Single hardcoded admin credential, seeded via configuration (username + hashed password, hashed with `PasswordHasher<T>` or bcrypt — never plaintext).
- JWT issued on login, stored client-side in `localStorage`.
- Only the ticket update endpoint (status/resolution edit) is gated behind `[Authorize]`. Viewing tickets and creating new tickets remain anonymous/public.

### AI summary
- Provider: Gemini (free tier).
- Triggered synchronously during `POST /tickets`, with a short timeout (~5s).
- Wrapped in try/catch behind an `IAiSummaryService` interface; any failure (missing key, timeout, API error) results in `summary: null` and does not block ticket creation.

### Email
- `IEmailService` interface. `ConsoleEmailService` (logs to server console) built first and used as the default; `SmtpEmailService` (Gmail) added later as a drop-in swap via configuration — no changes to calling code.
- Triggered on: ticket creation (with tracking link `{frontendBaseUrl}/tickets/{id}`), status change, resolution change — each gated on the value actually having changed.

### Secrets
- .NET User Secrets for local development (`Jwt:Key`, `Gemini:ApiKey`, `Gmail:AppPassword`). No real secrets committed; required keys documented in the project README.

### Frontend
- Vite + React + TypeScript.
- React Router: `/` (tickets table), `/tickets/:id` (detail view, real route, not a modal).
- Plain `fetch` via a small typed `api.ts` client; component-local state only, no global state library.
- Tailwind CSS for styling; blue accent color applied consistently across all screens (login, new-ticket, table/detail), reconciling the mismatched accent colors between the provided mockups.
- Login screen omits the "Register" link/flow present in the mockup (deferred per scope decision above).

## Testing Decisions

Good tests here verify externally observable behavior of a service (given these inputs/state, what does it return or persist) rather than internal implementation details, so they stay stable across refactors.

Backend unit tests only (no frontend tests), targeting the service layer, roughly 8-12 tests total:
- **`TicketService`**: status filter, text search (name/description), pagination boundaries, status-change detection (does/doesn't trigger email logic), resolution-change detection.
- **`TicketRepository`**: write-then-read round-trip against a temp JSON file; concurrent write safety.
- **`ImageStorageService`**: accepts valid extensions/sizes, rejects invalid extensions and oversized files.
- **`AuthService`**: valid credentials issue a token, invalid credentials are rejected.

`GeminiSummaryService` and `SmtpEmailService` are thin wrappers around external I/O and are not unit tested directly; their consumer (`TicketService`) is tested with `IAiSummaryService`/`IEmailService` mocked via their interfaces.

## Out of Scope

- User self-registration / sign-up flow (shown in the login mockup) — deferred indefinitely unless time remains after all four bonus features.
- Role-based authorization beyond a single binary admin/anonymous distinction.
- Enforced ticket status transition rules (state machine).
- Frontend automated tests.
- Multi-admin support / user management.
- Pixel-matching the provided mockups exactly — they're inconsistent with each other (differing accent colors) and are treated as a general style reference, not a spec.
- Production-grade hardening of the single-hardcoded-admin auth model (acceptable simplification for this exercise's scope; not intended as a real-world auth pattern).

## Further Notes

- The provided `dataset.json` is the authoritative schema reference where it conflicts with the written README — this is where the `imageUrl` and `summary` fields, and the exact status vocabulary (`New`/`In Progress`/`Resolved`/`Closed`), came from.
- The three provided screenshots (`login.png`, `new-ticket.png`, `ticket-manage.png`) disagree on accent color (coral vs. blue); blue was chosen as the single consistent accent per user decision.
- `MX_EX.slnx` currently exists as an empty solution stub and needs the actual backend project added to it.
