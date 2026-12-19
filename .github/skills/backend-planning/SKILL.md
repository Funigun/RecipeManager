---
name: backend-planning
description: Plan the backend part of a User Story in RecipeManager.API and write a companion plan beside the Story. Use when the user asks to plan a backend feature or slice. Read-only; never writes application code.
---

# Backend planning

Create an implementable backend plan beside the target Story. Do not write application code or plan UI work.

## Before writing

1. Read the target Story and its dependencies; read related Stories only when needed.
2. Check for `<feature-slug>-contracts.md` beside the Story. Use it only when `status: approved`; otherwise stop and suggest `contract-design`. Do not redefine its decisions.
3. Without a contract, define the endpoint shape in `Endpoints`.
4. Read `.github/instructions/backend.instructions.md` and follow its scoped domain lookup. Also read relevant ADRs, `.github/copilot-instructions.md`, and a reference feature in `RecipeManager.API/Features` using `backend-feature-slice`.
5. Inspect current code; plan only new or changed work.

## Plan format

Write `<feature-slug>-back-plan.md` beside `<feature-slug>-us.md` in the Story's feature folder:

```markdown
---
status: draft
story: <repo-relative path of target Story>
depends_on: [<repo-relative path to contract>]   # omit when there is no contract
---
# Backend plan: <Story title>

## Sources
| Item | Origin | Why needed now |
|---|---|---|

## Scope
<what is in and out of this slice>

## Defaults applied
- <low-risk default or assumption and its source>

## Domain and data changes
<entities, EF configuration, migrations, seed data>

## Endpoints
<only when there is no contract; otherwise link to it>

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | ... | ... | - | ... |

## Test plan
| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|

## Risks and open questions
- ...
```

## Planning rules

- In `Sources`, cite each detail borrowed from another Story with its path, exact criterion/rule, and why it matters here. Cite that Story in any dependent task.
- Use `backend-feature-slice` for layout and handler order: authorization → required not-found check → validation → operation.
- Use established patterns or reversible defaults for low-risk gaps and record them in `Defaults applied`. Put missing or conflicting decisions that affect correctness, product behavior, domain data, security, or architecture in `Risks and open questions`; do not guess them.
- Make tasks small, verifiable, ordered, and explicitly dependent with no cycles. Map every target acceptance criterion to a task and test row; report uncovered criteria.
- Name the narrowest build and test command for each task group.

## Finish

Present tasks, coverage, defaults, risks, and open questions. Ask for approval or changes. Set `status: approved` only after approval and when no blocking open questions remain.

## Do not

- Write or modify application code.
- Add requirements not supported by the Story or contract.
- Plan UI work.
