## Parent PRD

`issues/prd.md`

## What to build

The tickets table screen, end-to-end: server-side filtering/search/pagination through the API, rendered in a real table in the UI.

Backend: implement `GET /tickets?status=&search=&page=&pageSize=` — filters by status and by name/description text search, applies filter → count → paginate, defaults `pageSize` to 10. Response shape: `{ items, totalCount, page, pageSize }`.

Frontend: table view listing tickets (name, status, short description, summary if present), a status filter dropdown, a text search input, and pagination controls, all driven by the query params against the real endpoint.

See PRD sections: "API surface" (`GET /tickets`), "Frontend".

## Acceptance criteria

- [ ] `GET /tickets` supports `status`, `search`, `page`, `pageSize` query params and returns `{ items, totalCount, page, pageSize }`
- [ ] Status filter narrows results correctly; text search matches on name or description (case-insensitive)
- [ ] Pagination boundaries are correct (last partial page, empty page, `pageSize` default of 10)
- [ ] Frontend table renders live data from the endpoint with working status dropdown, search box, and pagination controls
- [ ] Backend unit tests in `TicketService`: status filter, text search, pagination boundaries

## Blocked by

- Blocked by `issues/001-backend-scaffold-and-ticket-create.md`

## User stories addressed

- User story 4
- User story 5
- User story 6
- User story 7
