## Parent PRD

`issues/prd.md`

## What to build

Bonus feature (implied by the `dataset.json` schema, not the written README): let a customer optionally attach a photo when creating a ticket.

Backend: implement `ImageStorageService` accepting an optional image on `POST /tickets` (multipart), whitelisting `.jpg/.jpeg/.png/.webp`, 5MB max, rejecting invalid files with a 400 `ProblemDetails` before touching disk. Store accepted files under `wwwroot/uploads/{ticketId}{extension}`, served via static file middleware, and persist the relative path in `imageUrl` (matching the dataset's existing convention). All core ticket operations must keep working fine with `imageUrl: null`.

Frontend: add an optional image picker to the New Ticket modal; display the image on the detail view when `imageUrl` is present.

See PRD sections: "Image upload", "Validation".

## Acceptance criteria

- [ ] `POST /tickets` accepts an optional image file alongside the existing fields
- [ ] Valid images (`.jpg/.jpeg/.png/.webp`, ≤5MB) are stored under `wwwroot/uploads/{ticketId}{extension}` and served statically
- [ ] Invalid extension or oversized file returns 400 `ProblemDetails` and nothing is written to disk
- [ ] Ticket creation without an image still works, leaving `imageUrl: null`
- [ ] Detail view renders the image when `imageUrl` is present and renders fine when it's null
- [ ] Backend unit tests in `ImageStorageService`: accepts valid extensions/sizes, rejects invalid extensions and oversized files

## Blocked by

- Blocked by `issues/001-backend-scaffold-and-ticket-create.md`

## User stories addressed

- User story 2
