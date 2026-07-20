## Parent PRD

`issues/prd.md`

## What to build

Bonus feature: simulated email notifications at the three PRD-specified trigger points, via a console-logging mock service.

Backend: define `IEmailService` and implement `ConsoleEmailService` (logs the notification to the server console) as the default binding. Wire it into three call sites: ticket creation (`POST /tickets`, includes tracking link `{frontendBaseUrl}/tickets/{id}`), status change, and resolution change (both from `PUT /tickets/{id}`) — each email fires only when that specific field actually changed, using the change-detection built in `004-edit-ticket-status-resolution`.

See PRD sections: "Email", "API surface" (`POST /tickets`, `PUT /tickets/{id}`).

## Acceptance criteria

- [ ] `IEmailService` interface exists with `ConsoleEmailService` as the registered implementation
- [ ] Creating a ticket logs a confirmation email including the tracking link
- [ ] Changing only status logs a status-change email and does not log a resolution-change email
- [ ] Changing only resolution logs a resolution-change email and does not log a status-change email
- [ ] Changing both in one `PUT` logs both emails
- [ ] Saving with no actual field changes logs neither email

## Blocked by

- Blocked by `issues/004-edit-ticket-status-resolution.md`

## User stories addressed

- User story 3
- User story 10
- User story 11
