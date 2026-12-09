---
status: approved
story: Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md
---
# Contract: Maintain the global shopping-list category catalog

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| The catalog is global; administrators alone create, reorder, soft-delete, restore, and permanently delete entries. Regular users may select active categories. | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md` (Ownership and scope, Lifecycle behavior) | Defines authorization and the required mutations. |
| Names are required, at most 100 characters, and case-insensitively unique across active and inactive rows. Positions are unique, non-negative, and active rows precede inactive rows. | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md` (Validation and ordering, AC-60–AC-61) | Defines request validation, response ordering, and reorder invariants. |
| Soft-delete retains assignments, blocks new assignments, and moves the row to the end of the inactive group. Restore makes the row active at the end of the active group. | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md` (Lifecycle behavior, AC-62–AC-64) | Defines lifecycle command outcomes and their position changes. |
| Permanent deletion is allowed only when no Global or Private Ingredient references the row. | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md` (Lifecycle behavior, AC-65) | Defines the permanent-delete precondition. |
| The admin view supports All, Active, and Inactive filters; All is the initial filter. | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md` (UI behavior, AC-66) | Defines the admin list query and default filter. |
| Regular-user category selection returns active categories only; the fixed "Dishes" category is not a catalog row. | `Documentation/MVP/Domain.md` (Shopping-List Category > Rules) and the owning shopping-lists PRD (R-45) | Separates active selection options from the admin catalog and prevents system categories entering maintenance. |
| Requests use FluentValidation and operation errors map to `ValidationProblem`, while authorization and not-found outcomes use `ProblemHttpResult`. | Existing API patterns: `RecipeManager.API/Features/Validation/BaseValidator.cs`, `RecipeManager.API/Presentation/EndpointResultExtensions.cs`, and `RecipeManager.API/Features/Units` | Keeps errors consistent with the current API. |
| All catalog endpoints are new. Existing `ShoppingListCategory` is persisted under Ingredients and currently has `Id`, `Name`, and `Position`; no shopping-list-category API endpoints or action DTOs exist. | `RecipeManager.API/Domain/Ingredients/ShoppingListCategory.cs`, `RecipeManager.API/Persistance/Configuration/Ingredients/ShoppingListCategoryConfiguration.cs`, and current files under `RecipeManager.API/Features` | Confirms this contract adds API behavior rather than redefining existing endpoints. |
| New categories append to the end of the active group. Reorder moves one category to a target position. Backend and UI own separate contract/model types and follow their existing conventions. | User contract-review decisions | Resolves creation placement, reorder shape, and model ownership. |

## Endpoints

Proposed route group: `"/api/shopping-list-categories"`.

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| GetShoppingListCategories | GET `/api/shopping-list-categories?status={status}` | `RecipeManagerPolicy`; handler-level Admin check | Query `status`: `"All"`, `"Active"`, or `"Inactive"`; defaults to `"All"` | `GetShoppingListCategoriesResponse` | 200, 400, 401, 403 | New |
| GetActiveShoppingListCategoryOptions | GET `/api/shopping-list-categories/options` | `RecipeManagerPolicy` | — | `IReadOnlyList<ShoppingListCategoryOptionDto>`; active rows only, by `Position` | 200, 401 | New |
| CreateShoppingListCategory | POST `/api/shopping-list-categories` | `RecipeManagerPolicy`; handler-level Admin check | `CreateShoppingListCategoryRequest` | `ShoppingListCategoryDto` | 201, 400, 401, 403 | New |
| ReorderShoppingListCategories | PUT `/api/shopping-list-categories/order` | `RecipeManagerPolicy`; handler-level Admin check | `ReorderShoppingListCategoriesRequest` | `IReadOnlyList<ShoppingListCategoryDto>` | 200, 400, 401, 403, 404 | New |
| SoftDeleteShoppingListCategory | DELETE `/api/shopping-list-categories/{categoryId}` | `RecipeManagerPolicy`; handler-level Admin check | Route `categoryId: Guid` | 204 (no body) | 204, 400, 401, 403, 404 | New |
| RestoreShoppingListCategory | POST `/api/shopping-list-categories/{categoryId}/restore` | `RecipeManagerPolicy`; handler-level Admin check | Route `categoryId: Guid` | 204 (no body) | 204, 400, 401, 403, 404 | New |
| PermanentlyDeleteShoppingListCategory | DELETE `/api/shopping-list-categories/{categoryId}/permanent` | `RecipeManagerPolicy`; handler-level Admin check | Route `categoryId: Guid` | 204 (no body) | 204, 400, 401, 403, 404 | New |

## DTOs

### `ShoppingListCategoryDto`

| Field | Type | Nullable | Validation / meaning |
|---|---|---|---|
| `Id` | Guid | No | Stable category identifier. |
| `Name` | string | No | Required; at most 100 characters; unique case-insensitively across active and inactive categories. |
| `Position` | int | No | Unique and non-negative across the full catalog. |
| `Status` | string (`"Active"` or `"Inactive"`) | No | Selection availability; friendly enum value. |
| `Actions` | `ShoppingListCategoryItemActionDto` | No | Availability of item operations for this caller and row state. |

### `GetShoppingListCategoriesResponse`

| Field | Type | Nullable | Validation / meaning |
|---|---|---|---|
| `Status` | string (`"All"`, `"Active"`, or `"Inactive"`) | No | Effective filter after applying the default. |
| `Actions` | `ShoppingListCategoryCollectionActionDto` | No | Availability of collection operations. |
| `Categories` | `IReadOnlyList<ShoppingListCategoryDto>` | No | Filtered rows in ascending `Position` order. |

### `ShoppingListCategoryOptionDto`

| Field | Type | Nullable | Validation / meaning |
|---|---|---|---|
| `Id` | Guid | No | Identifier accepted by ingredient assignment APIs. |
| `Name` | string | No | Display name. |
| `Position` | int | No | Default active-catalog ordering value. |

### `CreateShoppingListCategoryRequest`

| Field | Type | Nullable | Validation / meaning |
|---|---|---|---|
| `Name` | string | No | Trimmed for whitespace detection; not empty; at most 100 characters; case-insensitively unique across all active and inactive rows. The created category is active and is placed after the last active category, shifting inactive positions while retaining their relative order. |

### `ReorderShoppingListCategoriesRequest`

| Field | Type | Nullable | Validation / meaning |
|---|---|---|---|
| `CategoryId` | Guid | No | Must identify an existing active category. |
| `TargetPosition` | int | No | Zero-based final position in the active group. Must be at least zero and less than the active-category count. Inactive positions are shifted as needed; inactive rows retain their relative order after the active group. |

### `ShoppingListCategoryCollectionActionDto`

| Field | Type | Nullable | Validation / meaning |
|---|---|---|---|
| `CanAdd` | bool | No | `true` only for an Admin. |
| `CanReorder` | bool | No | `true` only for an Admin when at least two active categories exist. |

### `ShoppingListCategoryItemActionDto`

| Field | Type | Nullable | Validation / meaning |
|---|---|---|---|
| `CanReorder` | bool | No | `true` when the caller is Admin and the category is active. |
| `CanSoftDelete` | bool | No | `true` when the caller is Admin and the category is active. |
| `CanRestore` | bool | No | `true` when the caller is Admin and the category is inactive. |
| `CanPermanentlyDelete` | bool | No | `true` when the caller is Admin, the category is inactive, and no Global or Private Ingredient references it. |

## Validators (Shared Contracts)

- `CreateShoppingListCategoryRequest`:
  - `Name.NotEmpty`: `"Shopping-list category name is required."`
  - `Name.MaximumLength(100)`: `"Shopping-list category name must not exceed 100 characters."`
  - Async case-insensitive uniqueness check across active and inactive rows: `"Shopping-list category name must be unique."`
- `GetShoppingListCategories` query filter:
  - `status`, when supplied, must equal `All`, `Active`, or `Inactive` case-insensitively.
  - Invalid value produces `"Status must be All, Active, or Inactive."` against `Status`.
- `ReorderShoppingListCategoriesRequest`:
  - `CategoryId` must identify an existing category; a missing ID yields NotFound.
  - The category must be active.
  - `TargetPosition` must be zero or greater and less than the active-category count.
  - Successful reorder assigns unique, contiguous positions to all rows: active rows first in their requested order, followed by inactive rows in their prior relative order.
- Lifecycle commands:
  - Soft-delete rejects an already inactive category with `"Shopping-list category is already inactive."`.
  - Restore rejects an already active category with `"Shopping-list category is already active."`.
  - Permanent delete rejects an assigned category with `"Shopping-list category is in use by one or more ingredients."`

The backend owns API request/response types and FluentValidation policies under the shopping-list-category feature, following current API conventions. The UI owns presentation models and UI validators, following Blazor conventions. The UI mirrors field-level rules for immediate feedback; the backend remains authoritative for uniqueness, existence, authorization, assignment checks, and current catalog state.

## Action DTOs

### Collection

- `CanAdd` is `true` for Admin callers and otherwise `false`.
- `CanReorder` is `true` for Admin callers when at least two active categories exist and otherwise `false`.

### Each item

- `CanReorder` is `true` for Admin callers on active rows.
- `CanSoftDelete` is `true` for Admin callers on active rows.
- `CanRestore` is `true` for Admin callers on inactive rows.
- `CanPermanentlyDelete` is `true` for Admin callers on inactive rows that have no Global or Private Ingredient assignments.

These flags guide UI availability and never replace endpoint authorization or operation precondition checks.

## Error cases

| Endpoint | Case | Outcome |
|---|---|---|
| Any endpoint | Missing/invalid authentication | 401 ProblemDetails produced by the authentication stack. |
| Admin catalog and all mutation endpoints | Authenticated caller is not Admin | 403 ProblemDetails with `detail = "You are not authorized to perform this action."` |
| GetShoppingListCategories | Invalid `status` | 400 `ValidationProblem` with title `"Validation failed"` and `errors.Status`. |
| Create | Empty, overlength, or case-insensitive duplicate name | 400 `ValidationProblem` with title `"Validation failed"` and `errors.Name`. |
| Reorder | `TargetPosition` is outside the active range, or the category is inactive | 400 `ValidationProblem` with title `"Validation failed"` and an error on `TargetPosition` or `CategoryId`. |
| Reorder | `CategoryId` does not exist | 404 ProblemDetails with `detail = "The requested resource was not found."` |
| Soft-delete | Category is already inactive | 400 `ValidationProblem` with `errors.CategoryId`. |
| Restore | Category is already active | 400 `ValidationProblem` with `errors.CategoryId`. |
| Permanent delete | Any Global or Private Ingredient references the category | 400 `ValidationProblem` with `errors.CategoryId`. |
| Item mutations | Category ID does not exist | 404 ProblemDetails with `detail = "The requested resource was not found."` |
| Unexpected failures | Server/database failure | 500 ProblemDetails; the UI keeps unrelated loaded catalog data and shows a request-error state. |

## Open questions

None outstanding.
