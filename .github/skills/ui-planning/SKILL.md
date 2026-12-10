---
name: ui-planning
description: Plan the Blazor UI part of a User Story and write a concrete companion plan beside the Story. Use when the user asks to plan a UI feature or slice. Identifies which backend endpoints are consumed. Read-only; never writes application code.
---

# UI planning

Turn a Story (and an approved contract, when one exists) into an ordered, implementable UI plan that names the backend it depends on.

## Before writing

1. Locate the target Story. Read every Story in `depends_on`, and consult related Stories in the same ProductBacklog context when the target lacks information required for this slice.
2. Read `.github/instructions/blazor.instructions.md` and follow its architecture.
3. Resolve the backend API to consume, in this order:
   1. `<Context>/<feature-slug>/<feature-slug>-contracts.md` beside the Story (must be `status: approved`).
   2. The OpenAPI document, when the project profile or solution provides one.
   3. Endpoint files in the owning API project (for example, `RecipeManager.API/Features/<Domain>` or `RecipeManager.Identity.API/Features/<Domain>`), their DTOs, and API-owned validators to understand request constraints.
4. If a required endpoint, field or link does not exist, record a `Backend gap` and stop planning the dependent tasks. Never invent an endpoint. Suggest running `backend-planning` or `contract-design` for it.
5. Reuse existing components, services and pages; inspect the UI projects before planning new ones.
6. Plan the view's component boundaries and model mapping responsibilities. Treat the view as the composition container and workflow orchestrator, not as a single component for all feature markup. Identify cohesive presentation components needed for areas such as filters/sorting, forms, responsive lists/tables, and dialogs. Keep API orchestration and workflow state in the slice root; child components receive data and callbacks. Put API-contract conversions on UI models, not as field-by-field mapping in views or clients. Do not omit a component boundary just to minimize planned files.
7. Identify filter, paging, and workflow-state models in the plan. Keep filter models feature-specific unless their meaning and lifecycle are genuinely shared; preserve separate draft and applied state when the UI has an explicit Apply action. Reuse shared `PageState` for paged features and derive `TotalPages` from `TotalCount` and `PageSize`.

## Plan format

Write the plan beside its Story as `<feature-slug>-ui-plan.md`. The feature folder is named for the Story's slug, and the Story file is `<feature-slug>-us.md`. Use this structure:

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

## Provenance (required)

- Every detail taken from a Story other than the target goes into `Sources`: Story path, the exact rule or criterion, and why it is needed at this stage.
- Conflicting or missing details go to `Risks and open questions`; never decide them silently.

## Rules for tasks

- Each task is small, verifiable and ordered; dependencies are explicit and acyclic.
- The file structure is a concrete implementation map, not a scaffold manifest: list every file expected to be created, modified, or deleted, once, with repository-relative paths and `[create]`, `[modify]`, or `[delete]` markers. Do not list unaffected files or generic folders as changes.
- Use exact paths and component/resource/test names supported by the repository and the Story. Every planned file must appear in at least one task, and every task's file references must appear in the file structure. Do not invent file names or routes to fill gaps; record unresolved choices under Risks and open questions.
- Every acceptance criterion of the target Story is covered by at least one task and test row. Report any that are not.
- Plan cohesive presentation components explicitly in the file structure and tasks. A view should compose these components while owning workflow orchestration; do not plan one monolithic view for substantial feature markup. Avoid creating components for markup with no distinct presentation or responsibility.
- Name the ownership and scope of filter and workflow-state models in the file structure. Do not plan generic shared state for feature-specific values or duplicate state that can be derived.
- Place API response/request mapping methods on the relevant UI models and include those model files in the plan when mapping is needed; API clients handle transport and deserialization.
- Inspect the existing UI test infrastructure. If there is no UI/component test harness, label the checks as manual browser verification instead of implying automated tests or inventing a test project.
- Plan UI-owned form validators where client-side feedback is useful. They may mirror API constraints, but must not reference or share API validator classes; the API remains authoritative.
- Cover loading, empty, error and validation states for each screen.

## Finishing

1. Show consumed API, backend gaps, tasks and open questions.
2. Ask the user to approve or request changes. On approval, set `status: approved`. Never approve while backend gaps or open questions remain.

## Do not

- Write or modify application code.
- Plan backend work; report gaps instead.
- Add requirements that are not in a Story or the contract.
