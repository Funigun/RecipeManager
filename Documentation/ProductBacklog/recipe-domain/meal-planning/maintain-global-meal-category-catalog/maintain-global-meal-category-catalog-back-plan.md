---
status: approved
story: Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-contracts.md]
---
# Backend plan: Maintain the global meal-category catalog

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Approved API contract | `Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-contracts.md` | Defines the endpoint set, DTOs, authorization, validation, lifecycle results, action flags, and error shapes. |
| Target Story | `Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-us.md` | Supplies catalog ownership and AC-23, AC-56 through AC-58, and AC-60 through AC-62. |
| Meal-plan category reference rule | `Documentation/ProductBacklog/recipe-domain/meal-planning/plan-dishes-by-meal-category/plan-dishes-by-meal-category-us.md` (AC-16: each saved Dish assignment has exactly one category from the global catalog and one serving) | The dropdown must return stable category IDs suitable for meal-plan entry references, and hard-delete must detect those references. |
| Approved meal-planning rules | `Documentation/ProductBacklog/recipe-domain/meal-planning/prd.md` (R-53 and R-54) and `Documentation/ProductBacklog/recipe-domain/meal-planning/decisions.md` (D-32) | Defines lifecycle, soft-delete retention, restore, hard-delete eligibility, and canonical case-insensitive name uniqueness. |
| Target domain model | `Documentation/MVP/Domain.md` (`Meal Category Aggregate`) | Confirms `Id`, `Name`, `Status`, global ownership, entry relationship, and lifecycle invariants. |
| Module ownership decision | `Documentation/ADR/0001-modular-monolith-module-boundaries.md` | Assigns the meal-category catalog to Catalog and meal-plan entries to Planning; the current code still uses one API/DbContext, so this slice must avoid introducing a parallel boundary architecture. |
| Backend conventions | `.github/copilot-instructions.md`, `.github/instructions/backend.instructions.md`, and `.github/skills/backend-feature-slice/SKILL.md` | Defines vertical slices, `IAppDbContext`, result mapping, FluentValidation, authorization-first handler ordering, EF configuration, and verification. |
| Reference feature | `RecipeManager.API/Features/Units`, especially `CreateUnitPolicies.cs`, `GetAllUnitsQuery.cs`, `DeleteUnitCommand.cs`, and `ActionDtos.cs` | Supplies authorization-policy, reusable validation, read projection, command handler, and action-DTO patterns. |
| Existing meal model | `RecipeManager.API/Domain/MealPlan/MealCategory.cs`, `MealCategoryId.cs`, `MealCategoryDomainValidator.cs`, `MealPlanEntry.cs`, and `Persistance/Configuration/MealPlanner/MealCategoryConfiguration.cs` | The category, strong ID, domain validator, entry relationship, and unique-name configuration already exist; this slice extends them rather than recreating them. |
| Current result model | `RecipeManager.API/Application/Result.cs` and `Presentation/EndpointResultExtensions.cs` | Current result mapping supports validation, authorization, and not-found only; the approved 409 lifecycle conflicts require a reusable conflict result. |
| Existing persistence/test shape | `RecipeManager.API/Application/Abstractions/IAppDbContext.cs`, `RecipeManager.API/Persistance/Migrations`, and the Units integration tests under `RecipeManager.Tests/CoreApi/Units` | `MealCategories` and `MealPlans` are already available through `IAppDbContext`; SQL Server migrations and HTTP integration-test fixtures are established. |

## Scope

In scope: the six approved routes for admin catalog listing, active dropdown selection, creation, soft deletion, restoration, and hard deletion; `MealCategory` lifecycle state and domain behavior; case-insensitive name validation; action DTO availability; a reusable 409 `ProblemDetails` result; EF migration and backend-focused unit, integration, and architecture verification.

Out of scope: category rename/update, UI implementation, meal-plan entry creation or modification, seed catalog entries, and any broader modular-monolith refactor. The Story and PRD are reconciled with the approved contract, which removes rename support.

## Domain and data changes

- Extend the existing `RecipeManager.Api.Domain.MealPlan.MealCategory` aggregate with an `Active`/`SoftDeleted` status, canonical trimmed creation, and explicit `SoftDelete`/`Restore` domain behavior. Keep the existing strongly typed `MealCategoryId`.
- Preserve entry history through the existing `MealPlanEntry.MealCategory` navigation and shadow `MealCategoryId`; retain `DeleteBehavior.Restrict`.
- Update `MealCategoryDomainValidator` so the entity also protects required, trimmed, maximum-length, and valid-status invariants.
- Update `MealCategoryConfiguration` to map `Status` as required and retain case-insensitive uniqueness for names across both statuses. The existing unfiltered unique index is compatible with the “all active and soft-deleted rows” rule; do not add a status filter.
- Generate one EF Core migration and update the model snapshot. Existing rows receive `Active`; no seed categories are introduced. The migration must be generated from the API project, not hand-edited.
- Add a shared meal-category name validator under `Features/Validation`; it trims before `NotEmpty`, length, and case-insensitive uniqueness checks. Handler code stores only the normalized name.
- Add a reusable `ConflictError` carrying detail text to `Result<T>` and map it to HTTP 409 `ProblemDetails`. Keep lifecycle failures distinct from 400 validation failures.

## Endpoints

The endpoint contract is fully defined by `Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-contracts.md`; do not add or redefine routes, DTOs, statuses, or rename behavior here.

## Tasks

Verification groups:

- After B-1 through B-3: `dotnet build RecipeManager.API\RecipeManager.Api.csproj`.
- After B-11: `dotnet test RecipeManager.Tests\RecipeManager.Integration.Tests.csproj --filter "FullyQualifiedName~MealCategories"`.
- After B-10: `dotnet test RecipeManager.Unit.Tests\RecipeManager.Unit.Tests.csproj --filter "FullyQualifiedName~MealCategory"`.
- Final gate: `dotnet test RecipeManager.Architecture.Tests\RecipeManager.Architecture.Tests.csproj`.

| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | Extend the existing `MealCategory` with status enum, canonical trimmed name creation, soft-delete/restore methods, and complete domain validation; do not add rename behavior. | `RecipeManager.API/Domain/MealPlan/MealCategory*.cs` | - | AC-23, AC-60, AC-61, AC-62, R-53, R-54 |
| B-2 | Update EF configuration for required status and retain the unfiltered case-insensitive unique name index; generate migration and snapshot with existing rows defaulting to `Active`. | `RecipeManager.API/Persistance/Configuration/MealPlanner/MealCategoryConfiguration.cs`, `RecipeManager.API/Persistance/Migrations` | B-1 | AC-23, AC-56, AC-57, AC-60, AC-61, AC-62, R-53, R-54 |
| B-3 | Add `ConflictError` and 409 mapping; add reusable meal-category name and lifecycle rules; add group routes, collection/item action DTOs, and command/query handler registration using existing discovery and DI conventions. | `Application/Result.cs`, `Presentation/EndpointResultExtensions.cs`, `Features/Validation`, `Features/MealCategories`, API dependency registration | B-1 | AC-23, AC-56, AC-57, AC-58, AC-60, AC-61, AC-62, R-25, R-53, R-54 |
| B-4 | Implement `GetMealCategories` as an admin-authorized unpaged, name-filtered, bidirectionally sorted projection of active and soft-deleted rows, with `CanAdd`, status, `IsInUse`, and item action flags. Authorize before querying; validate normalized `sortDirection` as `asc` or `desc`. | `RecipeManager.API/Features/MealCategories/Query/GetMealCategories` | B-3 | AC-23, AC-57, AC-58, AC-60, AC-61, R-25, R-53 |
| B-5 | Implement `GetMealCategoriesForDropdown` for any authenticated user, returning only active categories sorted A-Z with stable IDs. | `RecipeManager.API/Features/MealCategories/Query/GetMealCategoriesForDropdown` | B-3 | AC-23, AC-60, AC-61, R-15, R-16, R-25 |
| B-6 | Implement `CreateMealCategory`: authorize admin, trim and validate name, enforce unique name across all statuses, create with `Active`, save, and return 201 with the created DTO/location. | `RecipeManager.API/Features/MealCategories/Command/CreateMealCategory` | B-2, B-3 | AC-23, AC-62, R-25, R-54 |
| B-7 | Implement `SoftDeleteMealCategory`: authorize, load or return 404, apply the soft-delete lifecycle rule and return 409 if already soft-deleted, then apply domain soft deletion and save without removing or changing meal-plan entry references. | `RecipeManager.API/Features/MealCategories/Command/SoftDeleteMealCategory` | B-2, B-3 | AC-23, AC-60, R-53 |
| B-8 | Implement `RestoreMealCategory`: authorize, load or return 404, apply the restore lifecycle rule and return 409 if already active, then apply domain restore and save. | `RecipeManager.API/Features/MealCategories/Command/RestoreMealCategory` | B-2, B-3 | AC-23, AC-61, R-53 |
| B-9 | Implement `HardDeleteMealCategory`: authorize, load or return 404, query meal-plan entry references, return the exact 409 detail while unchanged when in use, otherwise delete and return 204. | `RecipeManager.API/Features/MealCategories/Command/HardDeleteMealCategory` | B-2, B-3 | AC-23, AC-56, AC-57, R-53 |
| B-10 | Add focused unit tests for status transitions, canonical name/domain invariants, and reusable name/lifecycle validation using isolated dependencies. | `RecipeManager.Unit.Tests/CoreApi/Domain` and validation test area | B-1, B-3 | AC-60, AC-61, AC-62 |
| B-11 | Add integration tests for all route contracts: auth/role failures, list/filter/sort/action flags, dropdown visibility, creation normalization/uniqueness, lifecycle 404/409 cases, retained references, and in-use hard-delete. Use the existing SQL Server/Testcontainers fixture. | `RecipeManager.Tests/CoreApi/MealCategories` | B-4, B-5, B-6, B-7, B-8, B-9 | AC-23, AC-56, AC-57, AC-58, AC-60, AC-61, AC-62 |

## Test plan

| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|
| Unit | New category starts `Active`; valid names are trimmed and invalid names rejected; soft-delete and restore enforce state transitions. | AC-60, AC-61, AC-62 | B-10 |
| Unit | Reusable meal-category name validation rejects empty/over-100 names and case-insensitive duplicates across active and soft-deleted rows. | AC-62, R-54 | B-10 |
| Integration | Anonymous requests return 401; regular users receive 403 on every admin endpoint while the active dropdown remains available. | AC-23, R-25 | B-11 |
| Integration | Admin creation trims and stores the name, returns 201/location/DTO, and makes the active category visible in the dropdown. Duplicate active or soft-deleted names differing only by case return the specified 400 shape. | AC-23, AC-62, R-54 | B-11 |
| Integration | Admin list is unpaged, includes both states, trims name filtering, supports asc/desc name sorting, defaults A-Z, and emits collection/item action availability including `IsInUse`. | AC-23, AC-57, AC-58, AC-60, AC-61 | B-11 |
| Integration | Soft deletion changes status but preserves the existing meal-plan entry, marks the admin item soft-deleted, exposes `CanRestore`/not `CanSoftDelete`, and removes the category from dropdown selection. | AC-60, R-53 | B-11 |
| Integration | Restore changes status to active, exposes selection again, and repeated restore returns the exact 409 detail. | AC-61, R-53 | B-11 |
| Integration | Hard delete returns 204 and removes an unreferenced category; referenced category returns exact 409 detail and remains unchanged. Missing IDs return 404. | AC-56, AC-57, R-53 | B-11 |
| Integration | Invalid `sortDirection`, repeated soft delete, and repeated restore use the contract's exact 400/409 `ProblemDetails` or `ValidationProblem` shapes. | AC-58, AC-60, AC-61 | B-11 |
| Architecture | Build the API and run the existing architecture suite to catch domain/persistence/feature-boundary regressions after the new slice and shared result type. | R-15, R-25, R-53, R-54; ADR 0001 | B-3, B-11 |

## Risks and open questions

- The admin UI prototype still needs a separate no-rename reconciliation before UI planning. That is outside this backend plan and does not change the approved API scope.
- **Migration data:** Existing `MealCategory` rows and any historical duplicate/collation-sensitive names must pass the new unique/required `Status` migration. Confirm production data before applying the generated migration; do not add cleanup or seed behavior to this slice without a requirement.
- The contract has no outstanding API questions. The open prototype concern is UI-only.
