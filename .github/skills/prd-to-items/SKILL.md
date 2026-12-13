---
name: prd-to-items
description: Interview the user about a high-level approved PRD story map, then create detailed User Story files under `Documentation/ProductBacklog`. Use when the user says "create work items", "split PRD" or "prepare backlog". Generates Stories only; never generates Tasks or publishes to an external provider.
---

# PRD to items

Turn an approved PRD's high-level story map into detailed User Story documents in the repository work-item hierarchy. Work with the user to define story scope, behavior, and acceptance criteria before writing; do not fill gaps by guessing from code, conventions, or similar features. These files are the source of truth; the work-item CLI reads them but does not create or edit them.

## Before writing

1. Locate the approved PRD only under `Documentation/ProductBacklog`. Single-context PRDs may live at `Documentation/ProductBacklog/<Context>/prd.md`; domain-context PRDs live at `Documentation/ProductBacklog/<Domain>/<Context>/prd.md` (for example, `recipe-domain/ingredients/prd.md` or `users-domain/identity-management/prd.md`); existing Feature PRDs may still use `Documentation/ProductBacklog/Epics/<Epic>/Features/<Feature>/prd.md`. If the user identifies a context or Feature, use that PRD; otherwise ask which one when multiple PRDs are available. If the PRD is missing or `status` is not `approved`, stop and suggest preparing or approving it with `create-prd`.
2. For a domain-context PRD, read its domain root's `overview.md` and `decisions.md` when present, its adjacent `decisions.md`, any context PRDs that own referenced cross-context rules, domain documents named in **Documentation targets**, the PRD's UI and UX needs when present, and the selected Story templates. Apply the same domain-document check to single-context and existing Feature PRDs. Follow cross-context `R-` references to their owning PRDs. Treat explicit approved decisions as established requirements; do not ask the user to repeat them. If an explicitly named target-domain document is missing required approved changes, suggest running `domain-designer` first.
3. Inspect the selected PRD folder's existing story feature folders and Stories before writing. Preserve existing paths and statuses. If the proposed story map would replace, split, or materially change an existing Story, ask the user how to handle it before editing; do not leave superseded Stories in an ambiguous state.
4. Present a proposed story map before drafting. Use the PRD candidates and their domain rules to suggest operation-level Stories such as list/browse, create, edit, and distinct lifecycle actions only when supported by the PRD. Let the user confirm, remove, add, or split candidates. Viewing one item's details may be part of the list Story or a separate Story; decide with the user for each feature.
5. Interview the user for each confirmed Story before writing it. Ask for the details relevant to that Story, and use approved PRD rules as established constraints. Do not treat source code, another feature's UI, or an old Story as approval for missing product behavior. If the user leaves a material decision open, record it as an open question and do not invent a criterion.
6. For each confirmed operation, keep backend and UI work in separate Stories. Keep each Story scoped to its layer and its operation. Do not collapse separate operations (for example create and edit, or archive and restore) into one Story merely because they use the same entity.
7. Gather the following details when relevant; ask only for information not already established:
   - **Every Story:** actor/role allowed to act, scope and outcome, permissions, important domain effects, and user-visible result where applicable.
   - **List/browse UI:** visible fields, default and selectable ordering, filters, pagination/page sizes, and whether item details are included or separate.
   - **Create/edit UI:** fields, requiredness and validation, interaction pattern (such as modal, page, or inline), cancel behavior, and where the user goes after save or cancel.
   - **Lifecycle UI:** exact action and resulting state, eligibility, confirmation needs (especially destructive actions), and navigation or feedback afterward.
   - **Backend behavior:** accepted behavior and domain constraints, authorization, state changes, and observable success/failure outcomes. Do not specify routes, payload schemas, or other API contract details; those belong to contract design.
8. After discovery, show the proposed Story set and unresolved questions for confirmation. Create one operation folder for each confirmed operation. When an operation has both backend and UI Stories, keep them paired in that folder as `<operation-slug>-backend-us.md` and `<operation-slug>-ui-us.md`. For a single-layer operation, use `<story-slug>/<story-slug>-us.md`. Do not create or rename ProductBacklog context, Epic, or Feature grouping folders or add metadata documents for them.

## Hierarchy and coverage

- Single-context Stories belong under `Documentation/ProductBacklog/<Context>/<operation-slug>/`; domain-context Stories belong under `Documentation/ProductBacklog/<Domain>/<Context>/<operation-slug>/`. For an existing Epic/Feature PRD, use `Documentation/ProductBacklog/Epics/<Epic>/Features/<Feature>/<operation-slug>/`.
- When an operation has backend and UI Stories, keep both files paired in the operation folder as `<operation-slug>-backend-us.md` and `<operation-slug>-ui-us.md`. For a single-layer operation, use `<story-slug>/<story-slug>-us.md`. The operation folder is the vertical feature folder; keep related contracts, backend/UI plans, reviews, and prototypes there, with prototypes under `prototype/`. This skill generates only the Story files.
- ProductBacklog documentation is the only source and destination for generated backlog Stories.
- Domain, context, Epic, and Feature grouping directories are grouping-only. Do not create domain, context, Epic, or Feature work-item documents, descriptions, or statuses.
- Generate one Markdown file per confirmed Story. Stories are split by operation and by backend/UI layer; keep each Story's scope and acceptance criteria clear for its layer.
- Use the UI and UX needs section only as screen and flow context for the approved Story criteria. Do not create Stories or behavior from screens, prototypes, or visual details alone.
- If a PRD candidate is broad, use the user interview to decide its operation-level and layer-level split. Do not rely on the PRD to contain enough detail for this split.
- Generate no Task items.
- A work item's ID is its repository-relative path. Do not add a separate key or numeric ID. Use repository-relative Story file paths in `depends_on`.
- Map every relevant `R-` rule, source `US-` candidate, and existing `AC-` criterion to a Story or explicitly classify it as cross-cutting, deferred, out-of-scope, or transition constraint. For new PRDs without `AC-` criteria, trace to the source candidate and `R-` rules. Do not create Stories for constraints that have no user outcome. Report any unclassified IDs; do not invent Stories or requirements to hide gaps.
- Set dependencies only when required by the PRD or its domain rules. Keep dependencies acyclic; do not add arbitrary related links.

## Choose a Story template

- Read the PRD's candidate-story section, its referenced domain rules, and any explicit open questions. Support new high-level story maps, concise legacy story cards with related-rule references, and older PRDs that place acceptance criteria directly under each story.
- Choose the template that best describes the primary behavior. Use the most specific matching template:
  1. `calculation-aggregation.md` for formulas, scaling, normalization, aggregation, or quantity fallbacks.
  2. `stateful-workflow.md` for multi-step flows with pending states, verification, recovery, or other state transitions.
  3. `collection-behavior.md` for collection membership, cardinality, uniqueness, date/category assignment, or multiple entries.
  4. `entity-lifecycle.md` for creating, updating, mapping, archiving, deleting, ownership, or required-field behavior.
  5. `capability.md` for simple browse, select, or single-action behavior not covered by a more specific template.
- Templates live in `.github/templates/user story/`. Read and apply one template per generated Story. If a Story includes secondary behavior, include it in the chosen template only when it is part of the same vertical slice. If the outcomes are independently demonstrable, split them when the PRD supports that split.
- Use the user's answers, existing PRD criteria, and domain rules to make each Story self-contained and testable. For high-level candidates, gather concrete behavior from the user rather than deriving it from the candidate's wording. Specify relevant UI details (visible fields, filters, sorting, pagination, forms, interaction pattern, confirmations, navigation) only after the user establishes them. Include validation, edge cases, permissions, and failure outcomes only when the PRD or user establishes them. Preserve unresolved product behavior as an open question; never infer security, validation, timing, or error-handling requirements.
- Story-level details explicitly confirmed by the user during preparation may be more specific than the PRD candidate. If an answer conflicts with an approved PRD rule or decision, stop and resolve the conflict with the user; do not silently alter the approved PRD.
- Remove unused optional sections and all template placeholders from generated files. Do not duplicate the whole PRD rule text when a concise criterion and rule reference are sufficient. Keep the source candidate `US-` ID and relevant `R-`/existing `AC-` IDs in a traceability section; use `AC-: None` when a new PRD has no detailed criteria.

```markdown
---
status: draft
depends_on: []
---
# <Story title>
```

- `status` must be one of `draft`, `ready`, `in_progress`, or `done`. New Stories start as `draft`.
- `depends_on` is a list of repository-relative paths to other Story files; use `[]` when there are no dependencies.
- Do not add an assignee field, separate work-item ID, provider metadata, or generated Task content.
- Preserve the file path and current status of an existing Story when updating it. Do not replace an existing file for an unrelated Story; ask the user if its identity or intended update is unclear.

## Finishing

1. Show a table of the selected context or Epic/Feature grouping, generated Stories and selected templates, covered candidate `US-`, `R-`, and `AC-` IDs, non-story constraints, open questions, and any unclassified IDs.
2. Ask the user to approve or request changes to the complete Story set. This is one approval for the set, not a separate context or Feature approval.
3. On approval, set each generated Story's `status` to `ready`. Apply requested changes and show the updated summary. Do not change existing Stories' statuses as part of approving the generated set.
4. The work-item CLI may be used to list, search, or inspect the files. It is read-only and must not be used to create, edit, or delete work-item files.

## Do not

- Run on a non-approved PRD.
- Generate Task items or Epic/Feature metadata documents.
- Add an assignee field, provider integration, or arbitrary related links.
- Publish work items or call `gh`, `az`, or any external provider API.
- Add requirements that are neither in the PRD/domain rules nor explicitly confirmed by the user during story preparation.
