## Parent PRD

`issues/prd.md`

## What to build

Bonus feature: auto-generate a short AI summary of the issue when a ticket is created, using Gemini.

Backend: define `IAiSummaryService` and implement `GeminiSummaryService` (Gemini free tier), called synchronously from `POST /tickets` with a short timeout (~5s). Wrap the call in try/catch — any failure (missing key, timeout, API error) results in `summary: null` and must never block ticket creation. Store the Gemini API key via .NET User Secrets (`Gemini:ApiKey`), never committed.

Frontend: display the `summary` field (when present) in both the tickets table and the detail view (already scaffolded in `002`/`003` to show it if available — this slice is what actually populates it).

See PRD sections: "AI summary", "Secrets".

## Acceptance criteria

- [ ] `IAiSummaryService` interface exists with `GeminiSummaryService` as the registered implementation
- [ ] Creating a ticket with a working Gemini key populates `summary` with a short generated summary
- [ ] Simulated Gemini failure (bad key, timeout, API error) still creates the ticket successfully with `summary: null`
- [ ] `Gemini:ApiKey` is read from User Secrets/config, not hardcoded or committed
- [ ] `TicketService` tests use a mocked `IAiSummaryService` to verify ticket creation succeeds regardless of summary outcome

## Blocked by

- Blocked by `issues/001-backend-scaffold-and-ticket-create.md`

## User stories addressed

- User story 18
- User story 19
