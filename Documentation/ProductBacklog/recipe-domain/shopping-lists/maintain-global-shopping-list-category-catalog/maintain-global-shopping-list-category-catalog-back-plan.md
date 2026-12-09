---
status: approved
story: Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-contracts.md]
---
# Backend plan: Maintain the global shopping-list category catalog

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Backend slice title, ownership, lifecycle, validation, ordering, and AC-23/AC-60 through AC-67 | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md` | Defines the complete target behavior and acceptance coverage. |
| Approved endpoint routes, methods, auth, request/response shapes, validators, action flags, error cases, and decisions on catalog placement and reorder shape | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-contracts.md` | This plan implements the approved contract without redefining it. |
| R-04 and R-25 category ownership, active selection, assignment, ordering, and lifecycle rules | `Documentation/ProductBacklog/recipe-domain/shopping-lists/prd.md` (Shopping-list categories) | Confirms product rules and relationship to later shopping-list generation. |
| Category fields `Name`, `Position`, and `Status`; Global and Private Ingredient relationships; active-first ordering; fixed `Dishes` category | `Documentation/MVP/Domain.md` (Shopping-List Category) | Defines the target domain model and persistence invariants. |
| Shopping-list categories belong to the Catalog side of the modular monolith and use the existing physical database | `Documentation/ADR/0001-modular-monolith-module-boundaries.md` | Keeps this slice inside existing `Ingredients`/Catalog-owned code and avoids new module infrastructure. |
| Vertical-slice layout, handler check order, endpoint/result mapping, FluentValidation, role policy, DI, EF, and migration rules | `.github/instructions/backend.instructions.md`, `.github/copilot-instructions.md`, and `.github/skills/backend-feature-slice/SKILL.md` | Defines required implementation and verification conventions. |
| Existing `ShoppingListCategory`, strong ID, domain validator, EF configuration, `IAppDbContext` DbSet, and Restrict relationships from both ingredient aggregates | `RecipeManager.API/Domain/Ingredients`, `RecipeManager.API/Persistance/Configuration/Ingredients`, and `RecipeManager.API/Application/Abstractions/IAppDbContext.cs` | Reuses the existing entity and references; identifies the missing status/lifecycle and position uniqueness. |
| Reference create/delete/query handlers, policies, action DTOs, route group, result mapping, scoped handler registration, and integration-test style | `RecipeManager.API/Features/Units`, `RecipeManager.API/Program.cs`, and `RecipeManager.Tests/CoreApi/Units` | Supplies the established endpoint, handler, authorization, DTO, registration, and test patterns. |

## Scope

In scope:

- Add active/inactive lifecycle and catalog-ordering behavior to the existing `ShoppingListCategory` domain entity.
- Enforce required name length, case-insensitive name uniqueness, unique non-negative contiguous positions, and Active-before-Inactive position order.
- Add the approved seven endpoints under `/api/shopping-list-categories`, with Admin-only catalog maintenance and active-category options for authenticated regular users.
- Preserve existing Global and Private Ingredient assignments through soft-delete and restore, and prevent permanent deletion while either aggregate references the category.
- Generate and update the EF migration/model snapshot for status and new database invariants.
- Add focused domain, integration, and architecture/build verification.

Out of scope:

- UI routes, controls, confirmation dialog, responsive/accessibility work, loading/empty/success presentation, and UI models; AC-67 remains a UI-plan concern.
- Ingredient create/update endpoint changes. Existing/new assignment endpoints must later use the active-options endpoint and remain backend-authoritative.
- The fixed code-defined `Dishes` category.
- Shopping-list generation changes. This slice preserves the data needed by generation but does not implement generation.

## Domain and data changes

- Extend `ShoppingListCategory` with `ShoppingListCategoryStatus` values `Active` and `Inactive`. Keep its strongly typed ID and use domain methods for initial placement, reorder, soft-delete, restore, and position updates rather than mutating state directly from endpoints.
- Add focused catalog-ordering behavior that receives all rows and produces unique contiguous positions: active rows first, then inactive rows. Use it for create, reorder, soft-delete, and restore; preserve inactive relative order after active operations and preserve assignments.
- Keep authorization in operation policies. Keep request shape and async database checks in FluentValidation policies. Return domain/state failures as established `ValidationError` values, not 500 responses.
- Update `ShoppingListCategoryConfiguration` with required status, status check constraint, unique `Position` index, and the existing name-uniqueness index under the database's case-insensitive collation. Keep `GlobalIngredient` and `PrivateIngredient` category relationships as shadow-FK navigations with `DeleteBehavior.Restrict`.
- Generate one migration from the updated model. It must add `Status` for existing rows, add the status constraint and unique position index, and update the model snapshot. Before applying an index or constraint, the migration must fail clearly on incompatible existing data rather than silently renumbering or discarding catalog data.
- Initialize all pre-migration rows as `Active`. Require their existing positions to be unique and non-negative; fail migration on invalid data rather than applying an implicit correction.
- Do not seed `Dishes`; it is not a catalog row.

## Endpoints

Use the approved contract without restatement: [maintain-global-shopping-list-category-catalog-contracts.md](maintain-global-shopping-list-category-catalog-contracts.md).

All endpoints use `RecipeManagerPolicy`; admin catalog and mutation handlers additionally use handler-level Admin authorization. Keep endpoint mapping in `Features/ShoppingListCategories` and shared route/tag/item-resource builders in `ShoppingListCategoriesGroup`.

## Tasks

| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | Add category status and lifecycle methods, including active creation, soft-delete, restore, and guarded position changes; update the domain validator for status and non-negative position. | `RecipeManager.API/Domain/Ingredients/ShoppingListCategory*.cs` | - | AC-62, AC-64, R-25 |
| B-2 | Add catalog ordering logic that moves a selected active category, appends a new category to the active group, appends deleted categories to inactive, appends restored categories to active, and renumbers the complete catalog contiguously. | `RecipeManager.API/Domain/Ingredients` | B-1 | AC-23, AC-61, AC-62, AC-64, R-25 |
| B-3 | Configure required status, valid-status check, unique position, and case-insensitive unique name; generate migration and snapshot updates while retaining Restrict ingredient relationships. Verify a clean database can migrate. | `RecipeManager.API/Persistance/Configuration/Ingredients/ShoppingListCategoryConfiguration.cs`, `RecipeManager.API/Persistance/Migrations` | B-1, B-2 | AC-60, AC-61, AC-63, AC-65, R-25 |
| B-4 | Add `ShoppingListCategoriesGroup`, route/resource builders, collection/item action DTOs, and reusable category DTO mapping. Create the DTOs in operation files unless shared reuse is demonstrated. | `RecipeManager.API/Features/ShoppingListCategories` | - | AC-23, AC-66 |
| B-5 | Implement admin `GetShoppingListCategories`: authorize in the handler, validate `status`, default to `All`, filter rows, order by `Position`, set action flags, and return `200`/documented errors. | `Features/ShoppingListCategories/Query/GetShoppingListCategories` | B-1, B-4 | AC-66, R-25 |
| B-6 | Implement authenticated-user `GetActiveShoppingListCategoryOptions`: query active rows only with `AsNoTracking`, order by `Position`, and project contract option DTOs. | `Features/ShoppingListCategories/Query/GetActiveShoppingListCategoryOptions` | B-1, B-4 | AC-23, AC-62 |
| B-7 | Implement Admin `CreateShoppingListCategory`: authorize, validate required/max-length/case-insensitive-unique name, append to active group, shift inactive positions, persist, and return `201`. | `Features/ShoppingListCategories/Command/CreateShoppingListCategory` | B-2, B-3, B-4 | AC-23, AC-60, R-04, R-25 |
| B-8 | Implement Admin `ReorderShoppingListCategories`: authorize, load target or return `404`, validate active state and target range, reorder one active category, renumber all rows, and return the active/inactive catalog in position order. Use a transaction if needed to satisfy the unique position constraint safely. | `Features/ShoppingListCategories/Command/ReorderShoppingListCategories` | B-2, B-3, B-4 | AC-23, AC-61 |
| B-9 | Implement Admin `SoftDeleteShoppingListCategory`: authorize, load or return `404`, validate current active state, mark inactive, move to end of inactive group, and retain all ingredient FKs. Return `204`. | `Features/ShoppingListCategories/Command/SoftDeleteShoppingListCategory` | B-2, B-3, B-4 | AC-62, AC-63 |
| B-10 | Implement Admin `RestoreShoppingListCategory`: authorize, load or return `404`, validate current inactive state, mark active at end of active group, renumber, and retain assignments. Return `204`. | `Features/ShoppingListCategories/Command/RestoreShoppingListCategory` | B-2, B-3, B-4 | AC-64 |
| B-11 | Implement Admin `PermanentlyDeleteShoppingListCategory`: authorize, load or return `404`, query both `GlobalIngredients` and `PrivateIngredients`; reject assigned categories with the contract validation error; otherwise remove and return `204`. | `Features/ShoppingListCategories/Command/PermanentlyDeleteShoppingListCategory` | B-3, B-4 | AC-65 |
| B-12 | Register all new command/query handlers as scoped services. Endpoint discovery, validators, and authorization policies use existing assembly scanning; do not add manual route mappings. | `RecipeManager.API/Program.cs` | B-5 through B-11 | AC-23, AC-60–AC-66 |
| B-13 | Add unit tests for lifecycle transition and catalog-ordering invariants, including create insertion, active reorder, soft-delete/restore placement, unique contiguous positions, and invalid state transitions. | `RecipeManager.Unit.Tests` | B-1, B-2 | AC-61, AC-62, AC-64 |
| B-14 | Add integration tests for authentication/role checks, query filters and ordering, action flags, validation messages and error keys, status codes, assignment preservation/exclusion, and permanent-delete blocking for Global and Private Ingredients. | `RecipeManager.Tests/CoreApi/ShoppingListCategories` | B-3 through B-12 | AC-23, AC-60–AC-66, R-25 |
| B-15 | Run the API build plus unit, integration, and architecture suites; apply any migration to a clean database and confirm all existing ingredient configurations still compile and migrate. | `RecipeManager.API`, test projects, migrations | B-13, B-14 | AC-23, AC-60–AC-66, R-04, R-25 |

## Test plan

| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|
| Unit | Active creation inserts before inactive rows; active reorder, soft-delete, and restore produce unique contiguous positions with active rows first. | AC-61, AC-62, AC-64 | B-13 |
| Unit | Invalid soft-delete/restore transitions and negative positions are rejected by domain behavior. | AC-62, AC-64, R-25 | B-13 |
| Integration | Missing/invalid authentication and regular-user mutation/admin-catalog attempts return 401/403 without exposing target existence. | AC-23, R-25 | B-14 |
| Integration | `All` is default; `All`/`Active`/`Inactive` filters accept case-insensitive values, reject invalid values on `Status`, and return rows by position with correct actions. | AC-66 | B-14 |
| Integration | Active options contain only active rows in position order and become updated after create, reorder, soft-delete, and restore. | AC-23, AC-62, AC-64 | B-14 |
| Integration | Create rejects whitespace/empty, overlength, and case-insensitive duplicate names across active and inactive rows with `errors.Name`; success appends before inactive rows and returns `201` plus location. | AC-23, AC-60 | B-14 |
| Integration | Reorder rejects missing target with 404, inactive category with `errors.CategoryId`, and out-of-range position with `errors.TargetPosition`; success preserves a unique active-first ordering. | AC-61 | B-14 |
| Integration | Soft-delete returns 204, preserves the Global and Private Ingredient references, excludes the row from active options, and moves it after active rows to the end of inactive rows. | AC-62, AC-63 | B-14 |
| Integration | Restore returns 204, preserves assignments, makes the row selectable, and appends it to the active group. | AC-64, AC-63 | B-14 |
| Integration | Permanent deletion removes an unassigned inactive category; Global or Private Ingredient assignment blocks deletion with `errors.CategoryId`; all missing IDs return 404. | AC-65 | B-14 |
| Integration | Database uniqueness/constraints back the application rules, and migrations succeed against a clean test database. | AC-60, AC-61, R-25 | B-3, B-15 |
| Architecture | Feature files remain in the Ingredients/Catalog side, use `IAppDbContext`, and introduce no reverse module dependency. | ADR 0001, R-25 | B-15 |

Narrow verification commands:

1. Domain work: `dotnet test RecipeManager.Unit.Tests/RecipeManager.Unit.Tests.csproj --filter FullyQualifiedName~ShoppingListCategory`
2. Feature work: `dotnet test RecipeManager.Tests/RecipeManager.Integration.Tests.csproj --filter "Core.Api=ShoppingListCategories"`
3. Persistence/model work: `dotnet build RecipeManager.API/RecipeManager.API.csproj --no-restore`, then apply migrations to the existing test/clean database through the project's integration fixture or migration command.
4. Final architecture gate: `dotnet test RecipeManager.Architecture.Tests/RecipeManager.Architecture.Tests.csproj`

## Risks and open questions

- **AC-67 has no backend implementation or test ownership.** It requires UI loading, empty, validation, request-error, success, responsive, keyboard, and accessible states and must be covered by a UI plan.
- **AC-63 only has an infrastructure-level backend assertion in this slice.** The category reference remains after soft-delete and active options exclude it; end-to-end generated-list grouping depends on a separate, not-yet-implemented shopping-list generation slice. That future slice must verify inactive category names still group existing assignments.
- **Position reindexing must account for the immediate unique `Position` index.** Mutations may need a transaction and a temporary non-colliding position phase to avoid transient unique-key violations during multi-row moves.
- The approved contract settles all endpoint/UI API semantics; no unresolved contract question exists.
- The existing-data migration rule is resolved: old rows become `Active`, existing positions must already be unique and non-negative, and invalid data makes the migration fail.
