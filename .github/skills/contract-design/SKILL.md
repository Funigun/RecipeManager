---
name: contract-design
description: Design the API contract between backend and UI for a User Story and write it in its ProductBacklog context. Use when planning a fullstack feature, or when the user says "design the contract" or "define the API". Plans only; never writes application code.
---

# Contract design

Settle the backend/UI contract before either side is planned. The output is the single source of truth that `backend-planning` and `ui-planning` both reference.

## Before writing

1. Read the target Story and every Story in its `depends_on`. Read related Stories in the same ProductBacklog context when the Story is silent about a detail the contract needs.
2. Read the affected aggregates in the domain document named by the Story's owning PRD, plus existing endpoints under `RecipeManager.API/Features/<Domain>` and DTOs in API Shared. Reuse existing endpoints and DTOs when they fit.
3. Read existing request validators in the owning API project to establish server-side validation rules. The UI owns its form validators separately; do not design a shared validator class or project dependency between the API and UI.
4. Record every fact taken from a Story other than the target one as a cross-story source (see Provenance).

## Contract content

Write `<Context>/<feature-slug>/<feature-slug>-contracts.md`, where `<Context>` contains the target Story's PRD and the feature folder is named for that Story. The Story file is `<feature-slug>-us.md`. Use the same repository-relative front matter and these sections:

```markdown
---
status: draft
story: <repo-relative path of target Story>
---
# Contract: <Story title>

## Sources
| Item | Origin | Why needed now |
|---|---|---|

## Endpoints
| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|

## DTOs
<field, type, nullability, validation rule per DTO>

## Request validation
<API-owned request validators to add or change, with rules. The UI may mirror these rules in UI-owned FluentValidation validators for client-side feedback; the API remains authoritative.>

## Action DTOs
<collection-level and item-level action DTOs returned by each response, including each boolean field and the condition that makes it true>

## Error cases
<NotFound, Authorization, Validation outcomes per endpoint and their ProblemDetails shape>

## Open questions
- <anything unresolved; blocks approval>
```

## Provenance (required)

- Anything decided or inferred from a Story other than the target must appear in `Sources` with the Story path, the exact rule or criterion used, and why this slice needs it at this stage.
- If sources conflict, do not choose silently: list the conflict under `Open questions`.
- If a needed detail exists in no Story, add it to `Open questions`; do not invent it.
- Describe UI action availability with response action DTOs, following existing patterns such as `CollectionActionDto` and `ItemActionDto` in `RecipeManager.API/Features/Units/ActionDtos.cs`. Specify each action flag and its condition. These flags guide the UI and do not replace backend authorization.
- Do not add HATEOAS links to the contract.

## Finishing

1. Show the endpoint and DTO tables plus open questions.
2. Ask the user to approve or request changes. On approval, set `status: approved`. Never approve with open questions.

## Do not

- Write or modify application code.
- Plan implementation tasks; that belongs to `backend-planning` and `ui-planning`.
- Redefine an existing endpoint's behaviour without flagging it as a breaking change.
