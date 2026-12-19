---
name: ui-planning
description: Plan the Blazor UI part of a User Story and write a concrete companion plan beside the Story. Use when the user asks to plan a UI feature or slice. Identifies which backend endpoints are consumed. Read-only; never writes application code.
---

# UI planning

Create an implementable UI plan beside the target Story. Do not write application code or plan backend work.

## Before planning

1. Read the target Story and its dependencies; read related Stories only when needed to understand the target. Read `.github/instructions/blazor.instructions.md` and follow its UI and scoped domain-lookup guidance.
2. Resolve the API in this order: `<Context>/<feature-slug>/<feature-slug>-contracts.md` beside the Story (only when `status: approved`), relevant OpenAPI, then endpoints, DTOs, and validators in the owning API.
3. Inspect only relevant UI pages, slices, components, clients, and test infrastructure.
4. If a required endpoint, field, or link is missing, record a `Backend gap` and stop planning dependent work. Do not invent it; suggest `backend-planning` or `contract-design`.

## Plan format

Write `<feature-slug>-ui-plan.md` beside `<feature-slug>-us.md` in the Story's feature folder:

````markdown
---
status: draft
story: <repo-relative path of target Story>
depends_on: [<repo-relative path to contract>]   # omit when there is no contract
---
# UI plan: <Story title>

## Sources
| Item | Origin | Why needed now |
|---|---|---|

## Consumed API
| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|

## Backend gaps
- <missing endpoint, field or link; blocks dependent tasks>

## Defaults applied
- <low-risk default or assumption; state the established pattern or source used>

## Scope
<pages, components, navigation, render modes affected>

## File structure
```text
<repository-relative project path>/
├── <ExistingFile.razor> [modify] — <specific responsibility>
├── <NewFile.cs> [create] — <specific responsibility>
└── <ExistingTest.cs> [modify] — <specific coverage>
```

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | ... | ... | - | ... |

## Test plan
| Level | What is tested | Covers | Task |
|---|---|---|---|

## Risks and open questions
- ...
````

## Planning rules

- In `Sources`, cite each detail borrowed from another Story with its path, exact criterion/rule, and why it matters here.
- Use the Blazor instructions for component boundaries and UI conventions. Plan cohesive components, slice-owned orchestration, feature-specific state, and UI-model API mapping; do not plan a monolithic view or needless components.
- Plan UI-owned validators for useful client feedback. Use constraints from the relevant domain section and API contract/validator; never share API validator classes or invent constraints/defaults. Cover loading, empty, validation, and error states.
- Inspect test infrastructure. Use manual browser verification if no suitable UI test harness exists; do not invent a test project.
- Keep `File structure` exact and exhaustive: list each changed file once with a repo-relative path and `[create]`, `[modify]`, or `[delete]`. Every file must appear in a task, and task file references must appear there. Use only repository/story-supported names.
- Make tasks ordered, small, verifiable, with explicit acyclic dependencies. Map every target acceptance criterion to a task and test row.
- Record low-risk choices under `Defaults applied` using established patterns or simple reversible defaults. Put only blocking or material uncertainties in `Risks and open questions`; keep them distinct from backend gaps.

## Finish

Present the consumed API, backend gaps, defaults, tasks, test plan, and open questions. Ask for approval or changes. Set `status: approved` only after approval and when no backend gaps or blocking questions remain.

## Do not

- Write or modify application code.
- Plan backend work; report gaps instead.
- Add requirements not supported by the Story or contract.
