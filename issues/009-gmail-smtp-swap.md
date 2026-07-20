## Parent PRD

`issues/prd.md`

## What to build

Bonus feature: replace the console-mock email service with real Gmail SMTP sending, as a config-driven drop-in — no changes to any calling code (the three trigger points from `006-email-notifications-console-mock` stay untouched).

Backend: implement `SmtpEmailService` (the same `IEmailService` interface) using Gmail SMTP with an app password. Read `Gmail:AppPassword` (and sender address/config) from .NET User Secrets, never committed. Wire DI registration so the active implementation (`ConsoleEmailService` vs `SmtpEmailService`) is chosen by configuration.

See PRD sections: "Email", "Secrets".

## Acceptance criteria

- [ ] `SmtpEmailService` implements `IEmailService` and sends real email via Gmail SMTP using an app password
- [ ] Switching between `ConsoleEmailService` and `SmtpEmailService` is a configuration change only, with zero changes to `TicketService` or endpoint code
- [ ] `Gmail:AppPassword` is read from User Secrets/config, never hardcoded or committed
- [ ] All three trigger points (creation, status change, resolution change) work unchanged with the SMTP implementation active

## Blocked by

- Blocked by `issues/006-email-notifications-console-mock.md`

## User stories addressed

Enhances user stories 3, 10, 11 (real delivery instead of console mock).
