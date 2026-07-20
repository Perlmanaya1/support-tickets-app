## Parent PRD

`issues/prd.md`

## What to build

Final bonus pass: reconcile the UI to a single consistent look across all screens, and make the project runnable after a fresh clone by documenting required secrets.

Frontend: apply Tailwind CSS consistently across login, new-ticket, table, and detail screens with a single blue accent color (reconciling the mismatched coral/blue accents between the provided mockups, per PRD decision).

Docs: document the required secrets (`Jwt:Key`, `Gemini:ApiKey`, `Gmail:AppPassword`) and how to set them via .NET User Secrets in the project README, so the app runs end-to-end after a fresh clone without hunting for config.

See PRD sections: "Frontend" (Tailwind, blue accent), "Secrets", "Further Notes" (mockups disagree on accent color).

## Acceptance criteria

- [ ] Login, new-ticket, table, and detail screens use a consistent blue accent and consistent spacing/typography via Tailwind
- [ ] README documents each required secret, what it's for, and the exact command to set it locally
- [ ] A fresh clone + documented secret setup + `dotnet run`/`npm run dev` results in a fully working app (no missing-config errors)

## Blocked by

- Blocked by `issues/005-admin-authentication-jwt.md`
- Blocked by `issues/007-ai-summary-generation.md`
- Blocked by `issues/009-gmail-smtp-swap.md`

## User stories addressed

Supports the PRD's UI/UX and reproducibility goals (user stories 24, 25).
