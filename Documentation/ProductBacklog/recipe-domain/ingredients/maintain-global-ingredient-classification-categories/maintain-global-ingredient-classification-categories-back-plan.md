---
status: approved
story: Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-contracts.md]
---
# Backend plan: Maintain global ingredient classification categories

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Target Story | `Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-us.md` — ownership, lifecycle, validation, AC-48 through AC-54 | Defines the complete backend responsibility for this slice and its acceptance criteria. |
| Approved API contract | `Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-contracts.md` — `status: approved` | Settles routes, DTOs, authorization, validation messages, action flags, status transitions, paging, and ProblemDetails shapes. No endpoint detail is redefined here. |
| Ingredients PRD | `Documentation/ProductBacklog/recipe-domain/ingredients/prd.md` — R-33 and AC-48 through AC-54 | Confirms administrator ownership, separate catalogs, naming constraints, lifecycle behavior, and traceability. |
| Separation Story | `Documentation/ProductBacklog/recipe-domain/ingredients/keep-ingredient-classification-separate/keep-ingredient-classification-separate-us.md` — AC-28 | Confirms classification categories must never read, mutate, or substitute for shopping-list category rows. |
| Target domain | `Documentation/MVP/Domain.md` — Ingredient Classification Category | Confirms the strongly typed identity, required unique name, 100-character limit, and many-to-many global/private ingredient relationships. |
| Architecture decision | `Documentation/ADR/0001-modular-monolith-module-boundaries.md` — Catalog ownership and module dependency direction | Keeps this work inside the existing Ingredients/Catalog data boundary and avoids cross-module dependencies. |
| Backend feature convention | `.github/instructions/backend.instructions.md` and `.github/skills/backend-feature-slice/SKILL.md` | Requires Ingredients vertical slices, thin Minimal API endpoints, `IAppDbContext`, domain behavior, and authorization → not-found → validation → operation ordering. |
| Existing reference feature | `RecipeManager.API/Features/Units` | Reuses endpoint result mapping, route groups, action DTOs, admin policies, validation translation, and handler registration. |

## Scope

In scope:

- Active/inactive classification-category lifecycle and state transition behavior.
- Create, rename, soft-delete, restore, hard-delete, and authenticated paged list operations.
- Name filtering, All/Active/Inactive filtering, name sorting, and page sizes 5, 10, and 20.
- Admin-only writes and current-user action flags for every list/create/restore response.
- Shared request name validation, handler-level case-insensitive uniqueness, trimming, and contract ProblemDetails.
- Protection of existing global/private ingredient assignments during soft-delete, restore, and rename.
- Hard-delete checks across both global and private ingredient assignments.
- EF schema migration plus focused unit, integration, and architecture coverage.

Out of scope:

- Shopping-list category CRUD or reuse of shopping-list rows.
- A dedicated get-by-id endpoint.
- Inline row UI, Save/Cancel behavior, confirmation dialogs, or other UI work. The UI slice must own the Cancel half of AC-52.
- A new module/project structure; current Ingredients feature and domain locations remain in use.

## Domain and data changes

- Extend `IngredientCategory` with an `Active`/`Inactive` lifecycle state. Add domain methods for trimmed creation, rename, soft-delete, and restore. Invalid state transitions remain domain/application errors rather than direct property mutations.
- Keep the existing `IngredientCategoryId` strong ID and navigation-only relationships.
- Update `GlobalIngredient.AddCategory` and `PrivateIngredient.AddCategory` so inactive classification categories cannot be added. Existing assignments remain readable and remain attached across rename, soft-delete, and restore.
- Extend `IngredientCategoryDomainValidator` for the lifecycle state while retaining the 100-character name invariant.
- Extend `IngredientCategoryConfiguration` with the persisted state and a valid-state database check. Preserve the many-to-many join tables and required `Restrict` hard-delete safety supplied by explicit usage checks. Guarantee case-insensitive uniqueness for the full classification catalog, including inactive rows.
- Generate one EF migration from the updated model. Existing rows migrate as `Active`; the model snapshot is updated. Do not hand-edit generated migration or snapshot code.
- Add no seed data. Integration fixtures seed only the category and ingredient relationships needed by each test, then clean or isolate test state.

## Endpoints

Use the approved endpoint table, payloads, status codes, validation keys/messages, action rules, and lifecycle behavior in `Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-contracts.md`. All routes stay in `Features/Ingredients` under `/api/ingredient-categories`; no contract field is redefined in this plan.

## Tasks

| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | Add the shared `IngredientCategoryRequest` and `IngredientCategoryRequestValidator` with trimmed required and 100-character rules and the exact contract messages. Keep case-insensitive duplicate detection out of this UI-safe validator; it requires catalog data. Register the shared validator for API use. | `RecipeManager.Api.Shared/Contracts/Ingredients`, `RecipeManager.API/Program.cs` | - | AC-54, R-33 |
| B-2 | Add classification-category lifecycle state and behavior: create as active, trim/rename, soft-delete, restore, and reject invalid operations. Add active-category guards to both global and private ingredient category assignment methods. | `RecipeManager.API/Domain/Ingredients/IngredientCategory.cs`, status type, domain validator, `GlobalIngredient.cs`, `PrivateIngredient.cs` | - | AC-48, AC-49, AC-50, AC-54, R-33 |
| B-3 | Update EF mapping and generate the lifecycle migration. Persist state for existing/new rows, retain name length and case-insensitive uniqueness, enforce valid status values, and preserve both many-to-many join relationships. Verify hard deletion cannot cascade through either assignment set. | `RecipeManager.API/Persistance/Configuration/Ingredients/IngredientCategoryConfiguration.cs`, generated `Persistance/Migrations` | B-2 | AC-49, AC-50, AC-54, R-33 |
| B-4 | Add `IngredientsGroup`, collection/item action DTOs, route builders, and shared response mapping for `Active`/`Inactive` plus `canView`, `canEdit`, `canDelete`, `canRestore`, and `canHardDelete`. Use `ICurrentUser` roles and both assignment sets for hard-delete availability. | `RecipeManager.API/Features/Ingredients/IngredientsGroup.cs`, `ActionDtos.cs`, shared feature DTO/mapping area | B-2 | AC-50, AC-51 |
| B-5 | Implement `GET /api/ingredient-categories`: validate required status/page/pageSize/sortDirection, apply case-insensitive name contains filtering, sort by name, page through the filtered result, count total rows/pages, and project role/state/assignment-aware actions using one read-only query strategy rather than per-row queries. | `Features/Ingredients/Query/GetIngredientCategories` | B-1, B-4 | AC-48, AC-50, AC-51, AC-53 |
| B-6 | Implement create: admin policy, shared validation, trimmed case-insensitive uniqueness check, active domain creation, persistence, 201 response with row actions, and `Location` built by the group route helper. Handler order is authorization → validation → operation. | `Features/Ingredients/Command/CreateIngredientCategory` | B-1, B-2, B-3, B-4 | AC-48, AC-51, AC-52, AC-54 |
| B-7 | Implement rename: admin authorization, category lookup, shared validation, trimmed uniqueness excluding current ID, domain rename, and 204 response. Handler order is authorization → not found → validation → operation; existing assignments stay linked by identity. | `Features/Ingredients/Command/RenameIngredientCategory` | B-1, B-2, B-3, B-4 | AC-49, AC-51, AC-52, AC-54 |
| B-8 | Implement soft-delete: admin authorization, category lookup, required-state check, domain transition to inactive, and 204 response. Return the contract `CategoryId` validation error for an already inactive category without touching assignments. | `Features/Ingredients/Command/SoftDeleteIngredientCategory` | B-2, B-3, B-4 | AC-50, AC-51 |
| B-9 | Implement restore: admin authorization, category lookup, required-state check, domain transition to active, persistence, and 200 active item response. | `Features/Ingredients/Command/RestoreIngredientCategory` | B-2, B-3, B-4 | AC-50, AC-51 |
| B-10 | Implement hard-delete: admin authorization, category lookup, inactive-state check, then one global/private assignment check. Reject referenced rows with the contract error; otherwise remove the category and return 204. Never remove assignment links through a cascade. | `Features/Ingredients/Command/HardDeleteIngredientCategory` | B-2, B-3, B-4 | AC-50, AC-51 |
| B-11 | Register all command/query handlers, rely on endpoint discovery for the six endpoints, and declare endpoint response metadata for 200/201/204, 400, 401, 403, and 404 exactly as applicable. | `RecipeManager.API/Program.cs`, each operation endpoint | B-5 through B-10 | AC-48 through AC-54 |
| B-12 | Add focused domain and validation tests for lifecycle transitions, trimmed names, required/length validation, case-insensitive assignment state behavior, and both ingredient aggregate guards. Narrow command: `dotnet test RecipeManager.Unit.Tests\RecipeManager.Unit.Tests.csproj --filter "FullyQualifiedName~TargetDomainInvariantTests"` after extending that test class. | `RecipeManager.Unit.Tests/CoreApi/Domain/TargetDomainInvariantTests.cs` | B-1, B-2 | AC-48, AC-49, AC-50, AC-54 |
| B-13 | Add integration coverage for list filtering/sorting/paging/action flags and all five writes, including 401/403/404/400 cases, exact validation payloads, assignment preservation, trimmed duplicate checks, restoration, and hard-delete reference rules. Seed isolated category/ingredient fixtures in the existing SQL Server/Redis factory. Narrow command: `dotnet test RecipeManager.Tests\RecipeManager.Integration.Tests.csproj --filter "Core.Api=IngredientCategories"`. | `RecipeManager.Tests/CoreApi/IngredientCategories`, `CoreApi/TestFixtures/DatabaseSeeder.cs` as needed | B-11 | AC-48 through AC-54, R-33 |
| B-14 | Add architecture/persistence assertions for status mapping, case-insensitive unique catalog data, both skip navigations, and no cascade route from hard deletion into global/private ingredient assignments. Run `dotnet test RecipeManager.Architecture.Tests\RecipeManager.Architecture.Tests.csproj --filter "Core.Api=Persistence"`; then build with `dotnet build RecipeManager.API\RecipeManager.API.csproj`. | `RecipeManager.Architecture.Tests/CoreApi/DomainPersistenceModelTests.cs` | B-3, B-11, B-13 | AC-49, AC-50, R-33 |

## Test plan

| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|
| Unit | Required and 100-character rules use the approved messages; create/rename trim; category lifecycle rejects invalid transitions; active categories can be assigned and inactive categories cannot. | AC-48, AC-49, AC-50, AC-54 | B-12 |
| Unit | Global and private ingredient aggregates preserve existing category assignments while rejecting a new inactive assignment. | AC-48, AC-50 | B-12 |
| Integration | Create returns 201, active item/actions and correct `Location`; rename returns 204 and existing global/private join rows remain attached; names are persisted trimmed. | AC-48, AC-49, AC-52 (backend Save), AC-54 | B-13 |
| Integration | Non-authenticated users receive 401; authenticated non-admin users receive 403 for every write and receive false write action flags while listing. | AC-51 | B-13 |
| Integration | List applies All/Active/Inactive, case-insensitive name contains, A–Z/Z–A name sorting, one-based paging, 5/10/20 page sizes, totals, and empty-page behavior; invalid query keys return `ValidationProblem`. | AC-53 | B-13 |
| Integration | Soft-delete keeps both kinds of assignments and exposes Inactive; restore returns Active; hard-delete is rejected when active or referenced and succeeds after inactive/unreferenced; invalid states use `CategoryId` errors. | AC-50 | B-13 |
| Integration | Unknown IDs return the contract 404 for rename, soft-delete, hard-delete, and restore; create/rename return exact duplicate and empty/length `Name` failures. | AC-50, AC-54 | B-13 |
| Integration | Classification endpoints never return or mutate shopping-list categories; an active new classification row is available only in the classification catalog. | AC-48, AC-28 | B-13 |
| Architecture | EF model persists category status, keeps name constraints, uses global/private skip navigations, and exposes no assignment cascade that can delete ingredients. | AC-49, AC-50, R-33 | B-14 |

## Risks and open questions

- **Open coverage boundary:** AC-52 combines backend Save with UI Cancel. This plan covers Save through POST/PUT and integration tests only. Cancel leaves the UI-only unsaved row unchanged and has no API request; it must be covered by the UI plan/tests. The backend portion is fully covered.
- The approved contract adds `Active`/`Inactive`, while the current `Documentation/MVP/Domain.md` category table lists identity/name only. Treat the approved contract and Story lifecycle text as authoritative; update target-domain documentation in the separate documentation follow-up rather than inventing another state.
- The approved contract requires the shared validator to be usable by UI, but `RecipeManager.UI` currently does not reference `RecipeManager.Api.Shared`. Adding that reference and consuming the validator are UI-slice work and are excluded here.
- The category entity and both assignment joins already exist. This slice changes the entity state and adds features; it must not recreate the entity, strong ID, `IAppDbContext` sets, or join tables.
- The current ADR is proposed, not adopted. Follow its Catalog/Ingredients boundary because it matches current code and this Story, but do not perform the larger module-folder migration.
- No unresolved product decision remains, so the plan can be approved without changing the settled contract.
