# MVP Implementation Plan

## Purpose

Deliver the redesigned MVP in small, buildable, 45-60 minute sessions. Each topic starts from approved requirements, settles its API contract, implements the backend, then implements the consuming UI. Do not start a dependent model before its producer is complete.

## Current-state comparison

The MVP scope and domain documents are newer than the implementation:

| Area | Existing code | MVP target | Main gap |
|---|---|---|---|
| Units | Target model uses decimal conversion factors and `IsReferenceUnit`; admin API and UI exist | Global units, decimal factor, and zero or one `IsReferenceUnit` per group | Unit consumers still need their feature slices |
| Ingredients | Target Global/Private Ingredient models include mapping, status, primary unit, classification, shopping-list category, and preparation Recipe; no package/nutrition fields | Same target model, with separate catalogs | CRUD, mapping, conversions, archive endpoints, and ingredient UI remain |
| Recipe categories | Domain model exists; no API feature or functional admin UI was found | Same admin-maintained catalog | Add catalog endpoints and UI |
| Ingredient categories | Separate classification catalog with API and UI; shopping-list categories are a distinct model | Classification catalog kept separate from shopping-list categories | Ingredient CRUD still needs to consume both catalogs |
| Recipes | Target Recipe model and EF mapping exist; management endpoints/UI are not delivered | Same core model; remove ingredient nutrition; support preparation output and archive-safe references | No ready Recipe CRUD Story; implement endpoints/UI and preserve cookbook links |
| Cookbooks | Existing user CRUD and category hierarchy | Retain existing behavior; no MVP changes | Compatibility only |
| Dishes | Target user-owned Dish model and Dish-based meal-plan relationship exist; API/UI are not delivered | User-owned aggregate with required image/name, alternative recipes, and conditional nutrition | Backend, contracts, tests, and UI |
| Meal planning | Target date-only plan model exists; MealCategory catalog API/UI exist, but plan endpoints/UI do not | One date-only plan per user/day containing Dish entries, meal category, selected preparation, and one-serving semantics | Implement plan endpoints and UI |
| Shopping lists | Shopping-list category catalog API/UI exist; list generation is not delivered | On-demand result from plan or recipes, preparation expansion, scaling, conversion explanation and fallback | Implement generation after all source models are ready |
| UI | Units and category catalog slices exist; global ingredients, recipe categories, recipes, Dishes, meal plans, and shopping-list generation pages remain placeholders or absent | Complete UI for catalogs, ingredients, recipes, Dishes, planning, and shopping lists | Add approved screen stories/plans before complex feature UI |
| Identity | Registration/sign-in flows and password-change API exist; Profile page is a placeholder, and email-change/recovery endpoints are absent | Email verification change, password recovery, password change, existing auth flows | Identity stories and remaining endpoint/UI work |

## Verified progress

- **Complete:** D-01 through D-05 and the domain-refactor exit gate; U-01 Unit backend.
- **Implemented; manual UI walkthrough still needed:** U-02, C-01, and C-02. Full solution build and API integration coverage pass, but responsive/accessibility behavior has not been manually verified here.
- **Partial:** C-03 has domain support and invariant tests but no ingredient assignment API/UI; M-01 lacks the required rename operation.
- Other feature sections remain planned; do not mark them complete until their full endpoint/UI criteria and verification pass.
- **Verification:** solution build succeeded with 25 warnings and no errors; all 56 unit tests and 57 focused integration tests passed.

Baseline solution build succeeds with `dotnet build .\RecipeManager.slnx --no-restore --nologo`. Existing build warnings must be kept separate from regression failures.

## Non-negotiable order

1. **Requirements gaps and platform gates**
2. **Domain refactor and build recovery — complete**
3. **Units**
4. **Shopping-list categories and ingredient classification**
5. **Ingredients and conversions**
6. **Recipe categories and Recipes**
7. **Cookbooks compatibility**
8. **Dishes**
9. **Meal categories and Meal planning**
10. **Shopping lists**
11. **Identity self-service**
12. **UI shell and end-to-end hardening**

Identity UI may run in parallel with domain work after its API contract is approved. Domain/UI feature sections below must not run ahead of their backend prerequisites.

## Backlog coverage and gaps

### Ready now

- Units: `maintain-global-unit-groups`, `use-global-units`; approved contract at `Documentation\ProductBacklog/recipe-domain/units/maintain-global-unit-groups/maintain-global-unit-groups-contracts.md`.
- Categories: `maintain-global-shopping-list-category-catalog`, `categorize-ingredients-for-shopping-lists`, `keep-ingredient-classification-separate`.
- Ingredients: global/private CRUD, mapping, conversions, archive/delete.
- Dishes: personal Dishes and planning/nutrition.
- Meal planning: global meal categories and Dish-based planning.
- Shopping lists: direct recipe generation, plan generation, preparation expansion, normalization, on-demand behavior, and category ordering.

### Backlog gaps for feature delivery

- **Recipes:** the approved `recipe-domain/recipes/prd.md` defines the target domain plus retained current behavior, but not complete CRUD acceptance criteria. Resolve CRUD and create/approve a Recipe management Story before replacing Recipe endpoints/UI. These missing endpoint decisions do not block the D-01 through D-05 domain and EF refactor.
- **Identity:** the approved PRD has outcomes but no generated Story files. Run `prd-to-items` before identity endpoint/UI implementation. Identity does not block the recipe-domain refactor.
- **Feature UI:** before each UI slice, define feature-level UI needs in the owning PRD as needed and add approved, testable UI acceptance criteria to its Story, following `Documentation/MVP/UI-Specification.md`. Use prototypes only to resolve unclear flows. These requirements do not block domain or EF work.
- **Landing UI:** implemented and reconciled with the accepted public-header authentication actions. Story/plan metadata may be draft, but it is not a product blocker; update status metadata when the backlog workflow is next normalized.
- **UI proposals:** cook mode, timers, measurement toggle, wake lock, and visual-token discrepancies are proposals, not MVP commitments. Do not implement them without a product decision.

### Resolved domain decisions

- Dish name and image URL constraints are settled: name maximum 250 characters; valid image URL maximum 2,000 characters. Dish-to-Recipe cardinality is settled: one Dish has zero or more alternative Recipes, and each Recipe belongs to at most one Dish.
- Shopping-list category ordering is settled: admins own the default integer position; user default/alphabetical/item-count sorting is non-persisted.

### Questions still to settle before affected feature contracts

- Recipe ownership and CRUD outcomes, including deletion while referenced by Dishes/cookbooks/preparation ingredients.
- Identity email provider, verification/recovery token lifetime, and security behavior.
- Shopping-list conversion evidence format.
- Feature-specific screen flows, relevant states, and accessibility expectations, resolved in each Story per the UI specification before its UI plan.

Do not silently turn these gaps into implementation decisions. They gate the named endpoint or UI contracts, not the target domain/EF refactor. Use `grill-me` only for material questions the approved source documents do not answer; preserve existing approved decisions, update the owning PRD/Story only when needed, and approve it before that feature contract.

## How to run every topic

Use the following sequence. Skip only a step that is demonstrably complete and approved.

Before step 1, check the Story's UI criteria against `Documentation/MVP/UI-Specification.md`. Use `ui-prototyping` only for unclear flows; copy approved decisions into the owning PRD and Story before contract or UI planning. Do not create a screen-only Story unless it represents an independently demonstrable user outcome.

1. Invoke **`contract-design`** for the ready Story when backend and UI share behavior. Save `.work/<topic>/contract.md`; keep it `draft` until open questions are empty, then get approval.
2. Invoke **`backend-planning`** against the approved Story and contract. Approve `.work/<topic>/plan-backend.md`.
3. Invoke **`ui-planning`** against the same approved contract after backend prerequisites exist. Approve the companion `*-ui-plan.md`.
4. Invoke **`backend-feature-slice`** for one operation group, normally 1-3 endpoints per 45-60 minute session.
5. Run the narrowest API tests and solution build.
6. Invoke **`ui-feature-slice`** for one action or screen. Verify loading, empty, validation, submission-error, and success states.
7. Run the narrowest UI build plus relevant backend integration test.
8. Invoke the **`code-review` agent** for the changed diff when a session changes persistence, ownership, authorization, calculations, or an API contract.
9. Mark the Story done only when backend, UI, tests, and dependency consumers are all complete.

For a larger Story, use the custom **`planner` agent** to turn the approved backend/UI plans into the next 1-3 one-hour sessions; it must not introduce requirements.

## Session format

Every session must end with a green build and a reviewable diff:

- **0-5 min:** read the plan entry, approved contract, and current diff.
- **5-10 min:** invoke the named skill/agent and restate the session's one acceptance target.
- **10-45 min:** implement or correct only that target.
- **45-55 min:** run targeted tests/build and one manual UI check when UI changed.
- **55-60 min:** invoke `code-review` when required, record blockers, and write the next exact command/prompt.

Do not combine a schema refactor with shopping-list calculations in the same session. A domain/EF session may proceed from the approved Specification and Domain documents without a CRUD Story. Feature endpoint/UI work still requires an approved contract.

## Domain refactor

**Goal:** establish the target model without rebuilding every business feature at once. Keep existing endpoints compiling through compatibility mappings while model changes are introduced in dependency order.

### Domain refactor readiness

**Status: complete.** D-01 through D-05 and the domain-refactor exit gate are done. Feature slices below are unblocked with respect to the domain model, but still need their own approved Stories, contracts, and plans. Recipe CRUD, Identity, shopping-list presentation evidence, and feature UI stories remain later delivery work.

### D-00 — Resolve feature-delivery gates

- Sessions: Parallel with domain refactor; 1-2 before endpoint work
- Invoke: When endpoint/UI planning begins, review the approved Recipes PRD and decisions, then use `grill-me` only for unresolved Recipe CRUD questions; create/approve the missing Story from the existing PRD and resolved decisions (do not create a duplicate PRD). Use `prd-to-items` for Identity; use `ui-prototyping` only for unresolved feature-screen flows.
- Output:
  - Ready Recipe management Story/Stories grounded in the existing approved Recipes PRD.
  - Ready Identity Story files.
  - Approved decisions for identity tokens and UI states required by the next section.
  - Confirmed decisions for Dish constraints/recipe reuse and shopping-list category ordering, already documented in the owning source files.
- Stop rule: no endpoint/UI contract work for the affected feature while its material question is open. This stop rule does not block the target domain/EF model.

### D-01 — Baseline and migration strategy

- Sessions: 1 - complete
- Invoke: `domain-designer` only if `Documentation/MVP/Domain.md` needs correction; otherwise no domain-doc writing.
- Tasks:
  - Reconfirm baseline build and focused tests.
  - Do not delete or regenerate migrations during incremental domain work.
  - After the final target EF models are complete, remove each obsolete migration history and snapshot in `RecipeManager.API` and `RecipeManager.Identity.API`, then generate one clean initial migration per DbContext.
  - Apply the regenerated baseline only to fresh databases. Do not attempt to upgrade databases created from the old migration chains.
  - Agree that D-08 permits a fresh database and obsolete test data loss.
  - Keep the old migration files until the final migration-regeneration step; approved database recreation permits their removal.
- Verification: `dotnet build .\RecipeManager.slnx --no-restore --nologo`.

### D-02 — Core IDs and shared value objects

- Sessions: 2 - complete
- Invoke: `backend-feature-slice` for implementation discipline; `code-review` agent for ID/value conversion changes.
- Tasks:
  - Add strongly typed IDs for new aggregate roots: ShoppingListCategory, MealCategory, Dish, and any separate global/private ingredient identity chosen by the approved contracts.
  - Introduce decimal/numeric conversion semantics already approved by the Units contract.
  - Move nutrition toward recipe and Dish-specific value objects; do not leave ingredient nutrition.
  - Add EF converters/configurations and `IAppDbContext` sets together.
- Verification: API and architecture test build; no endpoint behavior change yet.

### D-03 — Units domain replacement

- Sessions: 2 - complete
- Invoke: `contract-design` only if the approved Units contract needs a correction; otherwise `backend-feature-slice`.
- Tasks:
  - Replace `IsBaseUnit`/`PrimaryUnit` with `IsReferenceUnit` and the approved factor semantics: `1 current unit = factor reference units`; the reference factor is exactly `1`.
  - Add domain rule for zero or one reference unit per group and preserve temporary compatibility in current handlers.
  - Update existing Unit integration tests before changing dependent models.
- Verification: all Unit tests and solution build.
- Dependency unlock: all ingredient conversion contracts.

### D-04 — Ingredient domain replacement

- Sessions: 3 - complete
- Invoke: `backend-feature-slice` from the approved Specification/Domain. Use `contract-design` later, before replacing the Ingredient endpoint surface.
- Tasks:
  - Introduce global/private ingredients, owner/mapping/status/primary-unit, classification categories, shopping-list category, and a private-ingredient preparation-recipe reference.
  - Move conversions to global ingredient ownership.
  - Remove package and ingredient nutrition from the target model.
  - Update old Ingredient feature handlers just enough to compile and return the supported target fields.
- Verification: Ingredient compile, old references located, target invariants covered by unit/integration tests.
- Dependency unlock: Recipe and shopping-list features.

### D-05 — Recipe, Dish, and planning model replacement

- Sessions: 4 - complete
- Invoke: `backend-feature-slice`; use `code-review` after each persistence step.
- Tasks:
  - Add Recipe ownership/output/preparation relationships and archive-safe ingredient reference handling.
  - Add Dish aggregate and alternative Recipe relationships.
  - Replace recipe-ID meal plan model with date-only plan and MealPlanEntry(Dish, optional preparation, meal category).
  - Add MealCategory and ShoppingListCategory EF configurations.
  - Adapt old endpoints only enough to compile; remove obsolete recipe-based meal-plan behavior after replacement endpoint exists.
- Verification: architecture tests plus domain unit tests; no orphaned EF mapping.
- Dependency unlock: vertical slices below.

### Domain refactor exit gate

**Status: complete**

Completed criteria:

- API and architecture tests build.
- Current features compile through target EF model.
- Clean database schema can be created.
- Units → Ingredients → Recipes/Dishes → MealPlan dependency direction is represented in contracts/configuration.
- No endpoint exposes obsolete package, ingredient nutrition, or old recipe-list meal-plan fields.

## Units

### U-01 — Complete Unit backend

**Status: complete.** Unit CRUD, reference-unit enforcement, and primary-unit lookup are implemented. The focused integration run passed.

- Sessions: 2
- Source: `maintain-global-unit-groups-us.md`, `use-global-units-us.md`, approved `maintain-global-unit-groups-contracts.md` contract.
- Invoke: `backend-feature-slice`.
- Implement:
  - Create/update/read/list/dropdown.
  - At-most-one-reference-unit enforcement.
  - Ordinary create/update support for setting, changing, or removing a group's reference status.
  - Block in-use deletion and update `GetPrimaryUnits` to return reference units.
- Verify: happy paths, zero-reference group, duplicate reference rejection, reference change, deletion in use, and decimal factor boundaries.

### U-02 — Unit admin UI

**Status: implemented; manual UI walkthrough pending.** Admin listing and create/edit/delete workflows are present and the UI build passed.

- Sessions: 2
- Invoke: `ui-planning`, then `ui-feature-slice`.
- Implement:
  - Admin list, create/edit, reference change, and delete failure state.
  - Existing admin navigation only after Unit endpoints are green.
- Exit gate: admin can configure each unit group and ingredient features can query units.

## Ingredient and shopping-list catalogs

### C-01 — Ingredient classification catalog

**Status: implemented; manual UI walkthrough pending.** The API catalog lifecycle, filtering, role behavior, and assignment-safe deletion have integration coverage; the admin UI slice is present.

- Sessions: 2
- Invoke: `contract-design` if existing endpoints do not match the target; then `backend-feature-slice` and `ui-feature-slice`.
- Preserve existing global admin CRUD where compatible; ensure it never functions as shopping-list grouping.

### C-02 — Shopping-list category catalog

**Status: implemented; manual UI walkthrough pending.** Catalog lifecycle, ordering, assignment-safe permanent deletion, filtering, and active-only options have API coverage; the admin UI slice is present.

- Sessions: 3
- Invoke: `contract-design` → `backend-planning` → `ui-planning` → implementation skills.
- Implement admin create, reorder, soft-delete, restore, permanent-delete, and All/Active/Inactive filtering; support unique default positions across active and inactive categories.
- Inactive categories remain valid for existing ingredient references and shopping-list grouping but are excluded from new assignment choices. Soft-delete moves them to the inactive tail; restore places them at the active tail.
- Permanent-delete is allowed only when no Global or Private Ingredient references the category. Keep the fixed code-defined `Dishes` category outside catalog management.
- Test case-insensitive name uniqueness across active and inactive records, unique positions, both delete operations, restore, role restrictions, assignment compatibility, filters, and responsive/accessibility behavior.

### C-03 — Category assignment compatibility

**Status: partial.** Domain models and invariant tests support the category relationship, but ingredient assignment workflows are not yet exposed by an API or UI.

- Sessions: 1
- Invoke: `backend-feature-slice`, then a small `ui-feature-slice`.
- Ensure one shopping-list category can be assigned to ingredients that have no preparation Recipe; classification categories remain many-to-many and optional.

## Ingredients

### I-01 — Global ingredient CRUD

- Sessions: 2
- Source: `maintain-global-ingredient-catalog.md`.
- Contract prerequisites: Units, Ingredient-domain categories, and Recipe-domain categories.
- Implement: admin-only create/update/read/list, required primary unit and shopping-list category, active/archive status, no package/nutrition, and no Recipe relationship.

### I-02 — Private ingredient CRUD and mapping

- Sessions: 3
- Source: `create-private-ingredients.md`, `map-private-ingredient-to-global.md`.
- Implement ownership, optional mapping, inherited primary-unit/conversion display, and unmapped behavior with no alternate conversions.
- UI: one private-ingredient create/edit slice; show inherited conversion information during mapping.

### I-03 — Global ingredient conversions

- Sessions: 2
- Source: `maintain-global-ingredient-conversions.md`.
- Implement admin conversion CRUD, validation against the owning ingredient, alternate Unit uniqueness, and exact decimal ratio behavior approved by the contract.

### I-04 — Archive/delete lifecycle

- Sessions: 1
- Source: `archive-or-delete-ingredients.md`.
- Implement archive when any Recipe ingredient references the ingredient; archived entries remain readable in old Recipes; block new use; permit permanent deletion only with no references.

### I-05 — Ingredient UI completion

- Sessions: 2
- Use `ui-feature-slice` to deliver browse/search, global/private visibility, create/edit/archive, mapping, conversions, and category assignment.
- Exit gate: Recipes can select active owned/global ingredients with valid Units and categories.

## Recipe categories and Recipes

### R-00 — Approve Recipe management work

- Sessions: 1
- Must finish the Recipe part of D-00 before endpoint replacement. D-04/D-05 domain model work may proceed first.
- Output: ready Story covering create/read/update/delete, ownership, recipe amount/output, servings, nutrition, sections/steps, ingredient lines, images, categories, and references, while preserving the approved Recipes PRD constraints.
- Use the existing PRD and decisions as inputs; resolve only unanswered CRUD behavior. Do not treat domain constraints as CRUD acceptance criteria by themselves.

### R-01 — Recipe categories

**Status: not complete.** The RecipeCategory domain type exists, but no catalog endpoint or functional admin UI was found; the current page is a placeholder.

- Sessions: 1
- Invoke: `backend-feature-slice` and `ui-feature-slice`.
- Retain the existing catalog; adjust API/UI only if the approved Recipe contract requires a change.

### R-02 — Recipe contract and backend

- Sessions: 4
- Invoke: `contract-design` → `backend-planning` → `backend-feature-slice`.
- Implement in this order:
  1. Read/list and DTO projection.
  2. Create with ingredients, output amount, servings, nutrition, sections and steps.
  3. Update with child reconciliation.
  4. Delete/reference rules and authorization.
- Test archived ingredient handling, recipe output, duplicate/missing category references, step ordering, and owner isolation.

### R-03 — Recipe UI

- Sessions: 4
- Invoke: `ui-planning` → `ui-feature-slice`.
- Implement list/detail, create, edit, and delete as separate slice roots. Reuse one intentionally shared form only for shared fields.
- Defer cook mode/timers/measurement switching unless separately approved.

### R-04 — Cookbooks compatibility

- Sessions: 1
- Invoke: `backend-feature-slice` or no code if existing tests already pass.
- Run all cookbook tests against refactored Recipe IDs and projections. Do not add cookbook behavior that the MVP does not request.

## Dishes

### DSH-01 — Contract and backend

- Sessions: 4
- Source: `manage-personal-dishes.md`.
- Invoke: `contract-design` → `backend-planning` → `backend-feature-slice`.
- Implement owner-scoped CRUD, the 250-character name limit, the valid 2,000-character image URL limit, zero or more alternative Recipes owned by one Dish, and standalone complete nutrition.
- Add rule tests for changing from standalone to recipe-associated and back.

### DSH-02 — Dish UI

- Sessions: 2
- Invoke: `ui-planning` → `ui-feature-slice`.
- Implement list/card detail, create/edit, Recipe association, and conditional nutrition fields.
- Exit gate: Meal planning can query a user’s Dishes and alternative Recipes.

## Meal categories and Meal planning

### M-01 — Meal category catalog

**Status: partial.** Create, list/filter, soft-delete, restore, hard-delete, and active-only selection are implemented and covered. The required rename operation is missing.

- Sessions: 2
- Source: `maintain-global-meal-category-catalog-us.md`.
- Invoke: fullstack sequence.
- Implement trimmed, case-insensitively unique, 100-character names through validation extensions under `RecipeManager.API/Features/Validation`; admin create/rename/soft-delete/restore; reference-safe hard-delete; and active-only regular-user catalog selection.

### M-02 — Meal plan backend

- Sessions: 4
- Source: `plan-dishes-by-meal-category.md`, `plan-dishes-and-use-their-nutrition.md`.
- Invoke: `contract-design` → `backend-planning` → `backend-feature-slice`.
- Implement:
  - One date-only plan per owner/day.
  - Multiple entries in one category.
  - Each entry equals one serving.
  - Exactly one associated Recipe selected when a Dish has alternatives.
  - Daily nutrition uses the selected Recipe or standalone Dish nutrition.
  - Missing nutrition marks totals incomplete, never zero.
- Remove old recipe-ID plan endpoint only after replacement endpoint and UI are ready.

### M-03 — Meal planner UI

- Sessions: 3
- Invoke: `ui-planning` → `ui-feature-slice`.
- Implement date navigation, category sections, add/repeat serving entries, required preparation selection, and complete/incomplete nutrition display.

## Shopping lists

Build only after Units, Ingredients, Recipes, Dishes, and Meal planning exit gates are complete.

### S-01 — Derived-list core service

- Sessions: 2
- Invoke: `contract-design` and `backend-planning`.
- Define one pure calculation boundary so endpoints do not duplicate aggregation:
  - Inputs from direct Recipes or MealPlan.
  - Output grouped by shopping-list category.
  - Amounts retain unit and conversion evidence.

### S-02 — Direct recipe and meal-plan generation

- Sessions: 3
- Sources: `generate-shopping-list-from-recipe.md`, `generate-shopping-list-from-meal-plan.md`, `generate-shopping-lists-on-demand.md`.
- Invoke: `backend-feature-slice`.
- Implement direct saved amounts and plan scaling by planned servings / Recipe servings.
- List a standalone planned Dish under the fixed `Dishes` category.
- Do not persist the list.

### S-03 — Preparation expansion and normalization

- Sessions: 4
- Sources: `expand-prepared-ingredients.md`, `normalize-shopping-list-quantities.md`.
- Invoke: `backend-feature-slice`; use `code-review` agent for calculation changes.
- Implement required-output scaling, recursive expansion safeguards, global/private mapping conversions, primary-unit normalization, and unconverted unit fallback without cross-unit combination.
- Add table-driven tests for each scale/convert/fallback path and conversion evidence.

### S-04 — Shopping-list UI

- Sessions: 3
- Invoke: `ui-planning` → `ui-feature-slice`.
- Implement Recipe selection, MealPlan selection, generation/loading/error state, category ordering, conversion notes, unconverted markers, and no persistence assumptions.
- Confirm the dedicated `Dishes` group cannot be administered or user-reordered.

## Identity self-service

Identity feature delivery starts after its D-00 Stories and security decisions. This track does not gate the recipe-domain refactor.

### A-01 — Contracts and backend

- Sessions: 4
- Source: generated Identity Stories from approved PRD.
- Invoke: `contract-design` → `backend-planning` → `backend-feature-slice`.
- Implement change password, request/confirm email change, and password recovery.
- Add token/email design only after D-00 decides delivery and lifetimes.
- Preserve current email until verification; enforce current-account ownership.

### A-02 — Account UI

- Sessions: 3
- Invoke: `ui-planning` → `ui-feature-slice`.
- Implement one Profile view with username, active email, inline password change, and inline email change/status. Keep recovery separate: email-only request in the shared authentication dialog and a dedicated reset-password route reached from the recovery link.

## UI shell and end-to-end integration

### UI-01 — Existing backlog plans

- Sessions: 3
- Invoke: `ui-feature-slice` with the approved versions of:
  - Choose authentication form, register, sign in.
  - Public, regular-user, and admin navigation.
  - Logout.
  - Landing page Story and plan.
- Do not consume draft plans as approved product scope.

### UI-02 — Route and feature integration

- Sessions: 3
- Invoke: `ui-feature-slice`, then `code-review`.
- Replace placeholder pages only after each backing slice exits.
- Resolve the regular-user Ingredients destination; do not route it to `/admin/ingredients`.
- Wire regular default to Dishes and admin default to Admin Panel.
- Keep navigation links role-aware and all routes authenticated as specified.

### UI-03 — MVP walkthrough and hardening

- Sessions: 2
- Invoke: `code-review` agent first for diff-wide issues; then `rubber-duck` agent for workflow gaps.
- Manual walkthrough:
  1. Admin creates units, categories, global ingredient, conversion, and meal category.
  2. User creates private ingredient, Recipe, Dish, and plan entries.
  3. Nutrition is complete/incomplete correctly.
  4. Direct and plan shopping lists scale, expand, normalize, and show fallback units.
  5. Account password/email/recovery flows and role navigation work.
- Final checks: solution build, API integration tests, architecture tests, and the narrowest Identity/UI tests available.

## Recommended session sequence

Use this sequence for the shortest path with no missing providers:

| Session | Section | Result |
|---:|---|---|
| 1 | D-01 | Baseline and migration strategy — complete |
| 2-3 | D-02 | IDs, value objects, converters — complete |
| 4-5 | D-03 | Unit target domain and existing endpoint compatibility — complete |
| 6-8 | D-04 | Ingredient target domain and build recovery — complete |
| 9-12 | D-05 | Recipe/Dish/MealPlan target EF model — complete |
| Parallel | D-00 | Prepare Recipe and Identity feature Stories before affected endpoint work |
| 13-14 | Units | Backend — complete |
| 15-16 | Units | Admin UI — implemented; manual walkthrough pending |
| 17-19 | Catalogs | C-01/C-02 implemented; manual walkthrough pending; C-03 remains partial |
| 20-25 | Ingredients | Global/private, mapping, conversions, lifecycle, UI |
| 26-34 | Recipes/Cookbooks | Contract, backend CRUD, UI, cookbook compatibility |
| 35-40 | Dishes | Contract, backend, UI |
| 41-48 | Meal planning | Meal categories, backend, UI |
| 49-59 | Shopping lists | Calculation core, generation, expansion, normalization, UI |
| 60-66 | Identity | Backend and account UI |
| 67-72 | UI integration | Shell, routes, role walkthrough, hardening |

The session count is a planning estimate, not permission to batch. A session with a blocked contract must end as a decision/approval session rather than starting implementation.

## Definition of done for each section

- For domain/EF sessions, approved Specification, Domain, Decisions, and current-behavior baseline exist; endpoint CRUD questions may remain outside the session.
- For endpoint/UI sessions, approved Stories, contracts, and plans exist; no material open question is silently assumed.
- Domain rules live in domain model, not only endpoint validators.
- Backend enforces ownership/role rules independently of UI.
- Shared validators/contracts prevent UI/backend divergence.
- Existing dependent slices still build.
- Focused tests cover success, role/owner, validation, reference, lifecycle, and calculation fallback.
- UI covers responsive list/form/detail states and user-safe errors.
- `code-review` has covered persistence, authorization, contract, and calculation changes.
- Story status and directly affected documentation are updated only after the behavior is verified.
