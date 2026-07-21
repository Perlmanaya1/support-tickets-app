## Parent PRD

`issues/prd.md`

## What to build

The single-ticket detail screen, accessible at a stable URL by unique ID.

Backend: implement `GET /tickets/{id}`, returning 404 (`ProblemDetails`) if the ID doesn't exist.

Frontend: add the React Router route `/tickets/:id` (a real route, not a modal) that fetches and displays the ticket's unique ID, customer details, full description, AI summary (if available), current status, and resolution text (if available).

See PRD sections: "API surface" (`GET /tickets/{id}`), "Frontend" (React Router).

## Acceptance criteria

- [ ] `GET /tickets/{id}` returns the full ticket for a valid ID and a 404 `ProblemDetails` for an unknown ID
- [ ] `/tickets/:id` route renders ID, customer details, description, summary (if present), status, and resolution (if present)
- [ ] Navigating directly to `/tickets/{id}` (e.g. pasted link) works without going through the table first

## Blocked by

- Blocked by `issues/001-backend-scaffold-and-ticket-create.md`

## User stories addressed

- User story 8
- User story 9
