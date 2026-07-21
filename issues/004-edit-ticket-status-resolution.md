## Parent PRD

`issues/prd.md`

## What to build

The edit flow on the detail view: changing status and/or resolution text in one save action. No auth gating yet (that's layered on in a later bonus slice) — this slice makes the endpoint open so the full flow is verifiable end-to-end first.

Backend: implement `PUT /tickets/{id}` accepting `{ status, resolution }`. Compare each field independently against the stored value (needed later for email-trigger logic) and persist the combined update with a new `updatedAt`. Status transitions are free-form (any value to any value, from the fixed vocabulary `New`/`In Progress`/`Resolved`/`Closed`) — no enforced state machine.

Frontend: on the detail view, add a status dropdown and a resolution textarea with a single "Save changes" action that calls `PUT /tickets/{id}`.

See PRD sections: "Data model (Ticket)" (status vocabulary, free-form transitions), "API surface" (`PUT /tickets/{id}`).

## Acceptance criteria

- [ ] `PUT /tickets/{id}` updates status and/or resolution together, updates `updatedAt`, and persists the change
- [ ] Any status can transition to any other status (no enforced rules)
- [ ] Unknown ticket ID returns 404 `ProblemDetails`
- [ ] Frontend detail view lets an editor change status and resolution and save both in one action
- [ ] Backend unit tests in `TicketService`: status-change detection and resolution-change detection (each field flags independently when it actually changed vs. unchanged)

## Blocked by

- Blocked by `issues/003-ticket-detail-view.md`

## User stories addressed

- User story 14
- User story 15
- User story 16
- User story 17
