---
status: approved
story: Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-us.md
---
# Contract: Maintain the global meal-category catalog

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Administrators maintain the global catalog; regular users may select active categories but cannot create, rename, soft-delete, hard-delete, or restore catalog entries. | `Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-us.md` (Ownership and scope; AC-23) | Defines authorization and the split between the admin catalog and regular-user selection endpoints. |
| Names are required, trimmed before validation and storage, at most 100 characters, and case-insensitively unique across active and soft-deleted categories. | Target Story (Lifecycle behavior; AC-62), `Documentation/MVP/Domain.md` (Meal Category > Fields) | Defines request validation and the canonical stored value. |
| Soft-deleted categories remain assigned to existing entries, are excluded from new selection, and can be restored. A category may be hard-deleted only when no meal-plan entry references it. | Target Story (Lifecycle behavior; AC-56, AC-57, AC-60, AC-61), approved `meal-planning/prd.md` (R-53) | Defines lifecycle endpoints, hard-delete conflict handling, and `Can*` action conditions. |
| The admin catalog is unpaged, sorted by name A-Z initially, supports name filtering and either sort direction, and includes active and soft-deleted categories with visible status. | Target Story (AC-58, AC-60) | Defines the admin list query and response fields. |
| Rename support is excluded from this contract; there is no category update endpoint or item edit action. | User decision approving this contract (2026-12-07) | Explicitly overrides the target Story's rename behavior and AC-55/AC-59 for this contract. The owning Story and its UI prototype must be reconciled before UI planning. |
| Each meal-plan entry has exactly one category from the global meal-category catalog. | `Documentation/ProductBacklog/recipe-domain/meal-planning/plan-dishes-by-meal-category/plan-dishes-by-meal-category-us.md` (AC-16) | Confirms that the regular-user selection endpoint must expose active catalog entries by stable ID for meal-plan assignment. |
| Authenticated API reads use `RecipeManagerPolicy`; current catalog mutations use handler-level `UserRoles.Admin` checks. | `RecipeManager.API/Features/Units/Query/GetAllUnits/GetAllUnitsEndpoint.cs`, `RecipeManager.API/Features/Units/Command/CreateUnit/CreateUnitPolicies.cs` | Reuses the repository's established endpoint authentication and admin authorization pattern. |
| Shared backend request-validation extensions for meal categories belong under `RecipeManager.API/Features/Validation`, following `UnitValidationExtensions.cs`. | Approved `meal-planning/decisions.md` (D-32), `meal-planning/prd.md` (R-54), and user decision on this contract | Establishes the backend validation location; the UI may duplicate only simple preflight rules and still relies on backend validation as authoritative. |
| Existing list responses expose collection-level `CanAdd` and item-level action flags. | `RecipeManager.API/Features/Units/ActionDtos.cs` and `GetAllUnitsQuery.cs` | Establishes action DTOs as UI guidance while backend authorization remains authoritative. |

## Endpoints

All routes are new. The regular-user selection endpoint returns only `Active` categories. The admin catalog endpoint returns both `Active` and `SoftDeleted` categories.

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| GetMealCategories | GET `/api/meal-categories?name={name}&sortDirection={asc\|desc}` | `RecipeManagerPolicy`; handler-level Admin check | Query: optional `name`, optional `sortDirection` default `asc` | `GetMealCategoriesCollectionResponse` | 200, 400, 401, 403 | New |
| GetMealCategoriesForDropdown | GET `/api/meal-categories/dropdown` | `RecipeManagerPolicy`; any authenticated user | None | `MealCategoryOptionDto[]` | 200, 401 | New |
| CreateMealCategory | POST `/api/meal-categories` | `RecipeManagerPolicy`; handler-level Admin check | `CreateMealCategoryRequest` | `MealCategoryDto` | 201, 400, 401, 403 | New |
| SoftDeleteMealCategory | POST `/api/meal-categories/{mealCategoryId}/soft-delete` | `RecipeManagerPolicy`; handler-level Admin check | Route ID | `MealCategoryDto` | 200, 400, 401, 403, 404, 409 | New |
| RestoreMealCategory | POST `/api/meal-categories/{mealCategoryId}/restore` | `RecipeManagerPolicy`; handler-level Admin check | Route ID | `MealCategoryDto` | 200, 400, 401, 403, 404, 409 | New |
| HardDeleteMealCategory | DELETE `/api/meal-categories/{mealCategoryId}` | `RecipeManagerPolicy`; handler-level Admin check | Route ID | None | 204, 400, 401, 403, 404, 409 | New |

The admin list is unpaged. The `name` filter, when supplied, is trimmed and uses case-insensitive `Contains` matching. `sortDirection` controls name ordering and defaults to `asc`. The active dropdown is always ordered by name A-Z.

## DTOs

### `CreateMealCategoryRequest`

| Field | Type | Nullable | Validation |
|---|---|---|---|
| `Name` | string | No | Trim before validation and storage. After trim: not empty, at most 100 characters, unique across all active and soft-deleted categories using case-insensitive comparison. |

### `MealCategoryDto`

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | Guid | No | Stable category identity. |
| `Name` | string | No | Canonical trimmed name. |
| `Status` | string enum (`Active` or `SoftDeleted`) | No | UI-visible lifecycle state. |
| `IsInUse` | bool | No | True when one or more meal-plan entries reference the category. Used to explain why hard delete is unavailable. |
| `Actions` | `MealCategoryItemActionDto` | No | Action availability for the current caller. |

### `GetMealCategoriesCollectionResponse`

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `Actions` | `MealCategoryCollectionActionDto` | No | Collection-level actions. |
| `Items` | array of `MealCategoryDto` | No | All matching categories; unpaged. Empty array when there are no matches. |

### `MealCategoryOptionDto`

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | Guid | No | Selection value persisted on a meal-plan entry reference. |
| `Name` | string | No | Display text. Only `Active` categories are returned. |

## Validators (`RecipeManager.API/Features/Validation`)

- Add a reusable meal-category name rule for `CreateMealCategoryRequest`.
- Normalize with `Trim()` before applying required, maximum-length, and uniqueness rules; the normalized value must be stored.
- Apply `NotEmpty`, maximum length `100`, and case-insensitive uniqueness across both `Active` and `SoftDeleted` rows.
- Validate `sortDirection` as exactly `asc` or `desc` after case normalization; an invalid value returns a `ValidationProblem`.
- Add a soft-delete lifecycle rule that rejects a category already in `SoftDeleted` state.
- Add a restore lifecycle rule that rejects a category already in `Active` state.
- Add a hard-delete-in-use rule that rejects deletion when any meal-plan entry references the category. This is a conflict, not a validation failure of the user's name input.

The UI may duplicate simple client-side preflight checks such as trimming, required, and maximum length. The backend remains authoritative for all validation, including lifecycle, existence, reference, and case-insensitive uniqueness checks.

## Action DTOs

### `MealCategoryCollectionActionDto`

| Field | Condition for `true` |
|---|---|
| `CanAdd` | Caller has the Admin role. |

### `MealCategoryItemActionDto`

| Field | Condition for `true` |
|---|---|
| `CanView` | Caller has the Admin role and is receiving the admin catalog item. |
| `CanSoftDelete` | Caller has the Admin role and `Status = Active`. `IsInUse` does not disable soft deletion. |
| `CanRestore` | Caller has the Admin role and `Status = SoftDeleted`. |
| `CanHardDelete` | Caller has the Admin role and `IsInUse = false`, regardless of `Status`. |

The selection response has no action DTO because it supplies values rather than catalog-management operations. These flags guide the UI and do not replace backend authorization or lifecycle checks.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| All | Missing or invalid authentication | 401 authentication `ProblemDetails` |
| Admin endpoints | Authenticated regular-user caller | 403 `ProblemDetails`: title is generated by the existing problem result; detail is `"You are not authorized to perform this action."` |
| Create | Trimmed name is empty or longer than 100 characters | 400 `ValidationProblem`: title `"Validation failed"`, status `400`, `errors.Name` with the failed rule message |
| Create | Name duplicates any active or soft-deleted category, ignoring case | 400 `ValidationProblem`: `errors.Name = ["Meal category name must be unique"]` |
| GetMealCategories | Invalid `sortDirection` | 400 `ValidationProblem`: `errors.SortDirection` describes the accepted values |
| SoftDelete/Restore/HardDelete | Category does not exist | 404 `ProblemDetails`: detail `"The requested resource was not found."` |
| SoftDelete | Category is already soft-deleted | 409 `ProblemDetails`: detail `"Meal category is already soft-deleted."` |
| Restore | Category is already active | 409 `ProblemDetails`: detail `"Meal category is already active."` |
| HardDelete | One or more meal-plan entries reference the category | 409 `ProblemDetails`: detail `"Meal category is in use and cannot be hard-deleted."`; the category remains unchanged |

Validation failures use the repository's `ValidationProblem` mapping. Authorization, not-found, and lifecycle conflict failures use `ProblemDetails` and do not return a success-shaped fallback.

## Open questions

None outstanding. The contract's explicit removal of rename support supersedes the target Story for planning purposes; reconciliation with the Story and prototype is required before implementation begins.
