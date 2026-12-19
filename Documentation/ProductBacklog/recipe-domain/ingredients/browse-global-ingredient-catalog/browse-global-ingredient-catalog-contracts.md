---
status: approved
story: Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-backend-us.md
---
# Contract: Browse global ingredient catalog

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Only administrators query the global catalog. The query supports combined status, name, shopping-list category, and classification-category filters; name matching is case-insensitive substring matching; category filters use any selected value within that filter. | Target Story (`Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-backend-us.md`, Behavior and Acceptance criteria) | Defines the endpoint audience, filter request, and matching behavior. |
| Sorting supports Name, PrimaryUnit, ShoppingListCategory, and Status in both directions. Name ascending is the default, Active precedes Archived in ascending status order, and page sizes are 5, 10, 25, and 50 with 10 as default. | Target Story (`Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-backend-us.md`, Behavior and Acceptance criteria) | Defines ordering, defaults, and paging request validation. |
| The table shows Name, Status, PrimaryUnit, ShoppingListCategory, and Actions. Archived rows have no Edit or Archive action, and Delete is disabled by recipe references. | `Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-ui-us.md` (Behavior and Acceptance criteria) | Cross-story source that defines the list-item response and action flags needed by the companion UI. |
| Create opens from the catalog list and is Admin-only. | `Documentation/ProductBacklog/recipe-domain/ingredients/create-global-ingredient/create-global-ingredient-ui-us.md` (Ownership and scope, Lifecycle behavior) | Cross-story source that requires collection-level add availability. |
| Active global ingredients may be edited by administrators; archived ingredients cannot be edited. | `Documentation/ProductBacklog/recipe-domain/ingredients/edit-global-ingredient/edit-global-ingredient-backend-us.md` (Ownership and scope) | Cross-story source that defines the Edit action condition. |
| Administrators may archive Active global ingredients; archived ingredients cannot be archived again. | `Documentation/ProductBacklog/recipe-domain/ingredients/archive-global-ingredient/archive-global-ingredient-backend-us.md` (Ownership and scope, Lifecycle behavior) | Cross-story source that defines the Archive action condition. |
| Administrators may permanently delete Active or Archived global ingredients only when no recipe ingredient entry references them. | `Documentation/ProductBacklog/recipe-domain/ingredients/permanently-delete-global-ingredient/permanently-delete-global-ingredient-backend-us.md` (Ownership and scope, Lifecycle behavior) | Cross-story source that defines the permanent-delete action condition and reference indicator. |
| Classification categories and shopping-list categories are separate catalogs. | `Documentation/ProductBacklog/recipe-domain/ingredients/keep-ingredient-classification-separate/keep-ingredient-classification-separate-us.md` (Behavior and AC-28) | Cross-story source that keeps the two category filters and DTO fields distinct. |
| Inactive classification categories retain existing assignments but cannot be assigned to new ingredients; the catalog filters must keep them selectable for browsing existing assignments. | `Documentation/ProductBacklog/recipe-domain/ingredients/prd.md` (R-33, AC-50) and `Documentation/MVP/Domain.md` (Ingredient Classification Category > Rules) | Explains why the classification filter must receive Active and Inactive category values. |
| Each Global Ingredient has one PrimaryUnit, one ShoppingListCategory, and an `Active` or `Archived` status. Permanent deletion is blocked while recipe ingredient entries reference it. | `Documentation/MVP/Domain.md` (Global Ingredient Aggregate > Fields, Relationships, Rules) | Defines list-item fields and the reference state used by action availability. |
| Current API read endpoints use `RecipeManagerPolicy`, handler-level Admin authorization, API-owned FluentValidation policies, `RequestParametersDto`, and `EndpointResultExtensions` for 400/403 ProblemDetails mapping. | `RecipeManager.API/Features/Ingredients/Query/GetIngredientCategories`, `RecipeManager.API/Features/ShoppingListCategories/Query/GetShoppingListCategories`, `RecipeManager.API/Features/Validation`, and `RecipeManager.API/Presentation/EndpointResultExtensions.cs` | Reuses established route, paging, validation, and error conventions. |
| The two filter controls need complete, unpaged option lists, including inactive values for existing assignments. | `GET /api/ingredient-categories/options` and `GET /api/shopping-list-categories/options/all` | Dedicated option endpoints avoid paging the classification catalog and avoid coupling the browse UI to category-management models. |

## Endpoints

`/api/global-ingredients` is the new Global Ingredient route group.

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| GetGlobalIngredientCatalog | `GET /api/global-ingredients?status={all\|active\|archived}&name={name}&shoppingListCategoryIds={guid}&classificationCategoryIds={guid}&sortBy={name\|primaryUnit\|shoppingListCategory\|status}&sortDirection={asc\|desc}&page={page}&pageSize={5\|10\|25\|50}` | `RecipeManagerPolicy`; Admin role required by the handler | Optional `status`, `name`, repeated `shoppingListCategoryIds`, repeated `classificationCategoryIds`, `sortBy`, `sortDirection`, `page`, and `pageSize`. Defaults: `status=active`, `sortBy=name`, `sortDirection=asc`, `page=1`, `pageSize=10`. | `GetGlobalIngredientCatalogResponse` | 200, 400, 401, 403 | New |
| Get ingredient classification category filter values | `GET /api/ingredient-categories/options` | `RecipeManagerPolicy` | No request parameters; returns all active and inactive categories without pagination. | `IngredientCategoryOptionDto[]` | 200, 401 | New |
| Get shopping-list category filter values | `GET /api/shopping-list-categories/options/all` | `RecipeManagerPolicy` | No request parameters; returns all active and inactive categories without pagination, ordered by position. | `ShoppingListCategoryOptionDto[]` | 200, 401 | New; the active-only ingredient-assignment options endpoint remains unchanged |

For `shoppingListCategoryIds` and `classificationCategoryIds`, send one query key per selected GUID. Filters are combined with AND between filter types. Within each category filter, a row matches any selected ID. Omitting a filter means it is not applied.

## DTOs

### `GetGlobalIngredientCatalogResponse`

| Field | Type | Nullability | Validation / meaning |
|---|---|---|---|
| `Actions` | `CollectionActionDto` | No | Existing ingredient collection action DTO containing `CanAdd`. |
| `Ingredients` | `GlobalIngredientCatalogItemDto[]` | No; may be empty | Current page of matching global ingredients. |
| `Page` | integer | No | One-based effective page number. |
| `PageSize` | integer | No | Effective page size: 5, 10, 25, or 50. |
| `TotalCount` | integer | No | Count of all ingredients matching the filters, before paging. |
| `TotalPages` | integer | No | Number of pages for the matching rows and effective page size; zero when `TotalCount` is zero. |

### `GlobalIngredientCatalogItemDto`

| Field | Type | Nullability | Validation / meaning |
|---|---|---|---|
| `IngredientId` | Guid | No | Stable global-ingredient identity used by row actions. |
| `Name` | string | No | Persisted ingredient display name. |
| `Status` | string enum (`Active`, `Archived`) | No | Persisted lifecycle status. |
| `PrimaryUnitId` | Guid | No | Stable primary-unit identity. |
| `PrimaryUnitName` | string | No | Display text for the PrimaryUnit table column and primary-unit sort. Use the unit name, not a recipe-quantity-specific label. |
| `ShoppingListCategoryId` | Guid | No | Stable shopping-list category identity. |
| `ShoppingListCategoryName` | string | No | Display text for the ShoppingListCategory table column and its sort. |
| `ShoppingListCategoryStatus` | string enum (`Active`, `Inactive`) | No | Indicates when an existing assignment uses a deprecated/inactive shopping-list category. |
| `IsReferencedByRecipe` | boolean | No | True when one or more recipe ingredient entries reference this global ingredient. |
| `Actions` | `GlobalIngredientCatalogItemActionDto` | No | Row action availability for the current Admin caller. |

### Existing filter DTOs

`IngredientCategoryOptionDto` supplies `Id`, `Name`, and `Status`; inactive entries remain selectable and should be shown as deprecated.

`ShoppingListCategoryOptionDto` supplies `Id`, `Name`, `Position`, and `Status`; active and inactive entries remain available as filter values.

## Request validation

Add one API-owned validator for `GetGlobalIngredientCatalogRequest`. The UI owns separate filter state and client-side checks; API validation remains authoritative.

| Rule | Outcome |
|---|---|
| `status`, when supplied, is `all`, `active`, or `archived`, case-insensitively. | Default `active`; invalid values return an error on `status`. |
| `name`, when supplied, is an optional case-insensitive substring. | Trim leading/trailing whitespace for matching; do not add an unstated length limit. |
| Each `shoppingListCategoryIds` value is a GUID. | Invalid GUID binding returns 400. No value means no shopping-list category filter. |
| Each `classificationCategoryIds` value is a GUID. | Invalid GUID binding returns 400. No value means no classification-category filter. |
| `page`, when supplied, is a positive integer. | Default 1. |
| `pageSize`, when supplied, is 5, 10, 25, or 50. | Default 10. |
| `sortBy`, when supplied, is `name`, `primaryUnit`, `shoppingListCategory`, or `status`, case-insensitively. | Default `name`. |
| `sortDirection`, when supplied, is `asc` or `desc`, case-insensitively. | Default `asc`. |

Status sorting uses persisted `IngredientStatus` order so `Active` precedes `Archived` for ascending order and reverses for descending order. Primary-unit and shopping-list sorting use their displayed names.

## Action DTOs

### `CollectionActionDto`

Returned by `GetGlobalIngredientCatalog`.

| Field | Condition true |
|---|---|
| `CanAdd` | Current user has the Admin role. Because this endpoint is Admin-only, it is true for every successful response. |

### `GlobalIngredientCatalogItemActionDto`

Returned for every ingredient item.

| Field | Condition true |
|---|---|
| `CanEdit` | Current user is Admin and item `Status = Active`. |
| `CanArchive` | Current user is Admin and item `Status = Active`. |
| `CanPermanentlyDelete` | Current user is Admin and `IsReferencedByRecipe = false`, for either Active or Archived status. |

The UI labels `CanPermanentlyDelete` as Delete. The flags guide UI availability and never replace endpoint authorization or lifecycle/reference checks on the corresponding mutation.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| All | Missing or invalid authentication | 401 authentication `ProblemDetails`. |
| GetGlobalIngredientCatalog, GetShoppingListCategories | Authenticated caller is not Admin | 403 `ProblemDetails` with `detail`: `You are not authorized to perform this action.` |
| GetGlobalIngredientCatalog | Invalid `status`, GUID, `sortBy`, `sortDirection`, `page`, or `pageSize` | 400 `ValidationProblem` with title `Validation failed` and `errors` keyed by the invalid request field. |
| GetIngredientCategories, GetShoppingListCategories | Their existing documented query validation | 400 `ValidationProblem` or the endpoint's existing validation-problem mapping. |
| Any list endpoint | No matching rows | 200 with an empty item array and normal paging/filter metadata where applicable. |

These collection reads do not address one global ingredient, so `NotFound` does not apply.

## Open questions

- None.
