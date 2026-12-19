---
name: ui-feature-slice
description: Implement a Blazor UI vertical feature slice in RecipeManager.UI using the repository's slice, API, and presentation conventions.
---

# UI feature slice

Implement a focused feature in `RecipeManager.UI`; do not turn implementation into planning.

## Before editing

- Read `.github/instructions/blazor.instructions.md` once; it is the source for UI architecture, domain lookup, validation, actions, localization, and responsive patterns.
- Read the Story and acceptance criteria when provided. Use an accompanying plan for scope; an unapproved plan does not resolve open product decisions.
- Resolve the backend contract in this order: approved `<Context>/<feature-slug>/<feature-slug>-contracts.md`, relevant OpenAPI, then endpoint/request/response/validator code in the owning API.
- Inspect only the relevant UI slices, clients, shared components, and tests; reuse any domain section already read.
- Do not invent endpoints, fields, constraints, or initial data. Use an established pattern or simple reversible default for low-risk gaps and report it. Ask only when a gap blocks correctness or materially affects product behavior, data, security, or architecture.

## Implement

- Use existing API clients and shared HTTP infrastructure. Keep API-contract mapping on UI models, and UI validators separate from API validators. Mirror applicable request constraints; the API stays authoritative.
- Keep load and submit errors separate, preserve form state on failure, and show localized, user-safe messages.
- Keep the change within the requested UI scope. Do not implement backend work or add planning artifacts unless asked.

## Verify and hand off

- Cover applicable acceptance criteria and loading, empty, validation, and error states.
- Inspect the existing UI test setup, run the narrowest relevant build/tests, and use manual browser checks when no suitable UI test harness exists. Report checks you could not run.
- Summarize changed UI behavior and files; list defaults/assumptions, backend gaps, and blocking decisions.
