---
status: approved
story: Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-backend-us.md
---
# Contract: Browse the global recipe category catalog

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Administrators can retrieve categories of every type and status; regular recipe workflows can retrieve active categories; names are unique across all types and statuses. | Target Story (`Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-backend-us.md`, Behavior and Acceptance criteria) | Defines the two read audiences, returned lifecycle states, and global catalog scope. |
| The admin list filters All, Active, or Inactive; filters by name; sorts names A–Z or Z–A; and offers page sizes 5, 10, and 20. It defaults to All and A–Z. | `Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-ui-us.md` (Behavior; Acceptance criteria) | The API must support the companion UI's listed catalog controls and defaults. |
| Name filtering uses case-insensitive substring matching, the default page size is 10, lifecycle status uses `RecipeCategoryStatus` (`Active`, `Inactive`), and the backend exposes friendly labels for every `RecipeCategoryType`. | User-confirmed requirements; status enum pattern from `RecipeManager.API/Domain/Ingredients/IngredientCategoryStatus.cs` | Settles the catalog filter, paging default, lifecycle status type, and type-label source. |
| Only administrators can use the create and edit category flows. | `Documentation/ProductBacklog/recipe-domain/recipes/create-global-recipe-category/create-global-recipe-category-ui-us.md` (Ownership and scope); `Documentation/ProductBacklog/recipe-domain/recipes/edit-global-recipe-category/edit-global-recipe-category-ui-us.md` (Ownership and scope) | Limits the shared type-options endpoint to the audience that needs it for those flows. |
| Only admins create global categories; new categories are active. Names are trimmed, required, at most 100 characters, and case-insensitively unique across all types and statuses. | `Documentation/ProductBacklog/recipe-domain/recipes/create-global-recipe-category/create-global-recipe-category-backend-us.md` (Ownership and scope; Lifecycle behavior; Validation and edge cases) | Informs catalog action availability and confirms the catalog-wide identity rule. |
| Only admins edit categories; edits can change name or type without changing identity or recipe assignments. | `Documentation/ProductBacklog/recipe-domain/recipes/edit-global-recipe-category/edit-global-recipe-category-backend-us.md` (Ownership and scope; Lifecycle behavior) | Defines when the item-level edit action is available. |
| Only admins soft-delete active categories; soft-deleted categories become inactive and remain assigned to existing recipes. Only admins restore inactive categories; restored categories become active. | `Documentation/ProductBacklog/recipe-domain/recipes/soft-delete-global-recipe-category/soft-delete-global-recipe-category-backend-us.md` (Ownership and scope; Lifecycle behavior), `Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-backend-us.md` (Ownership and scope; Lifecycle behavior) | Defines status-based soft-delete and restore action availability and the active-only selection list. |
| Only admins permanently delete inactive categories with no recipe assignments. | `Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-backend-us.md` (Ownership and scope; Lifecycle behavior) | Defines the assignment indicator and permanent-delete action condition. |
| Recipe categories are optional on Recipes, must exist, and cannot be duplicated on one Recipe. | `Documentation/ProductBacklog/recipe-domain/recipes/prd.md` (R-50 — Recipe ownership, ingredients, and categories) | Confirms category IDs are existing catalog references used by recipe workflows. |
| `RecipeCategoryType` currently has `Events`, `Cuisine`, `Course`, `MealType`, and `CookingMethod`; nearby category APIs use an admin catalog plus a separate active-options endpoint and action DTOs. | `RecipeManager.API/Domain/Recipes/Enums/RecipeCategoryType.cs`; `RecipeManager.API/Features/MealCategories/MealCategoriesGroup.cs`; `RecipeManager.API/Features/ShoppingListCategories/ShoppingListCategoriesGroup.cs`; `RecipeManager.API/Features/MealCategories/ActionDtos.cs` | Reuses the existing type values and route/action conventions. |
| Existing paged category queries use a one-based positive page, validate page size against the UI choices, and return page metadata. | `RecipeManager.API/Features/Ingredients/Query/GetIngredientCategories/GetIngredientCategoriesPolicies.cs`; `RecipeManager.API/Features/Ingredients/Query/GetIngredientCategories/GetIngredientCategoriesQuery.cs` | Provides an established API paging and response shape for the requested page-size controls. |

## Endpoints

All routes are new. All authenticated endpoints use `RecipeManagerPolicy`. The admin catalog and type options require the Admin role; active category options are available to any authenticated user.

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| GetRecipeCategoryCatalog | `GET /api/recipe-categories?status={all\|active\|inactive}&name={name}&sortDirection={asc\|desc}&page={page}&pageSize={5\|10\|20}` | `RecipeManagerPolicy`; Admin role required by the handler | `status`, `name`, and `sortDirection` are optional; `status` defaults to `all`, `sortDirection` defaults to `asc`. `page` is a required one-based positive integer. `pageSize` is optional, defaults to 10, and must be 5, 10, or 20 when supplied. | `GetRecipeCategoryCatalogResponse` | 200, 400, 401, 403 | New |
| GetActiveRecipeCategoryOptions | `GET /api/recipe-categories/options` | `RecipeManagerPolicy`; any authenticated user | No request parameters. | `RecipeCategoryOptionDto[]` | 200, 401 | New |
| GetRecipeCategoryTypes | `GET /api/recipe-categories/types` | `RecipeManagerPolicy`; Admin role required by the handler | No request parameters. | `RecipeCategoryTypeOptionDto[]` | 200, 401, 403 | New |

The catalog response contains active and inactive rows according to the selected status filter. `all` is a filter option, not a `RecipeCategoryStatus` value. The active-options response contains active rows only, across all `RecipeCategoryType` values. The type-options response contains all supported types with stable enum identifiers and friendly display names. The category catalog and active-options responses include the stable category ID and type.

## DTOs

### `GetRecipeCategoryCatalogResponse`

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `Actions` | `RecipeCategoryCatalogCollectionActionDto` | No | Collection-level catalog actions for the Admin caller. |
| `Categories` | `RecipeCategoryCatalogItemDto[]` | No | Current page of matching categories. Empty when there are no matches. |
| `Page` | integer | No | One-based page number. |
| `PageSize` | integer | No | Requested page size: 5, 10, or 20; defaults to 10 when omitted. |
| `TotalCount` | integer | No | Count of all rows matching the filters, before paging. |
| `TotalPages` | integer | No | Number of pages for the matching rows and selected page size. |

### `RecipeCategoryCatalogItemDto`

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | Guid | No | Stable category identity. |
| `Name` | string | No | Category name. |
| `Type` | string enum (`Events`, `Cuisine`, `Course`, `MealType`, `CookingMethod`) | No | Stable `RecipeCategoryType` identifier. |
| `Status` | `RecipeCategoryStatus` (`Active`, `Inactive`) | No | Catalog lifecycle status, persisted on the category. |
| `IsInUse` | bool | No | True when one or more Recipes reference this category. |
| `Actions` | `RecipeCategoryCatalogItemActionDto` | No | Action availability for the Admin caller. |

### `RecipeCategoryOptionDto`

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | Guid | No | Stable category identity used by recipe workflows. |
| `Name` | string | No | Category name. |
| `Type` | string enum (`Events`, `Cuisine`, `Course`, `MealType`, `CookingMethod`) | No | Stable type identifier; only active categories are returned. |

### `RecipeCategoryTypeOptionDto`

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | string enum (`Events`, `Cuisine`, `Course`, `MealType`, `CookingMethod`) | No | Stable identifier matching the `RecipeCategoryType` enum value; clients submit this value as the category type. |
| `Name` | string | No | Friendly label mapping: `Events` → `Events and occasions`; `Cuisine` → `Cuisine`; `Course` → `Course`; `MealType` → `Meal Type`; `CookingMethod` → `Cooking method`. |

### Action DTOs

| DTO | Field | Type | Nullable |
|---|---|---|---|
| `RecipeCategoryCatalogCollectionActionDto` | `CanAdd` | bool | No |
| `RecipeCategoryCatalogItemActionDto` | `CanView` | bool | No |
| `RecipeCategoryCatalogItemActionDto` | `CanEdit` | bool | No |
| `RecipeCategoryCatalogItemActionDto` | `CanSoftDelete` | bool | No |
| `RecipeCategoryCatalogItemActionDto` | `CanRestore` | bool | No |
| `RecipeCategoryCatalogItemActionDto` | `CanPermanentlyDelete` | bool | No |

The active-options response has no action DTO; it provides category choices, not catalog-management operations.

## Request validation

Add an API-owned validator for the catalog query. The API remains authoritative; any UI-side checks belong in UI-owned validators or filter state and must not share API validator classes.

- `status`: if supplied, accept `all`, `active`, or `inactive` (case-insensitive); default to `all`. `active` and `inactive` select the corresponding `RecipeCategoryStatus` value.
- `sortDirection`: if supplied, accept `asc` or `desc` (case-insensitive); default to `asc`.
- `page`: required positive integer, one-based.
- `pageSize`: optional integer; default to 10 and accept only 5, 10, or 20.
- `name`: optional substring filter; match case-insensitively. Do not impose an unstated input-length rule.
- The catalog query does not validate category-name uniqueness. That invariant belongs to category writes and spans all types and statuses.

## Action DTOs

### `RecipeCategoryCatalogCollectionActionDto`

| Field | Condition for `true` |
|---|---|
| `CanAdd` | Caller has the Admin role. |

### `RecipeCategoryCatalogItemActionDto`

| Field | Condition for `true` |
|---|---|
| `CanView` | Caller has the Admin role and receives this catalog item. |
| `CanEdit` | Caller has the Admin role. The edit Story does not restrict editing by status. |
| `CanSoftDelete` | Caller has the Admin role and `Status = Active`. |
| `CanRestore` | Caller has the Admin role and `Status = Inactive`. |
| `CanPermanentlyDelete` | Caller has the Admin role, `Status = Inactive`, and `IsInUse = false`. |

These flags guide the UI. They do not replace backend authorization or lifecycle checks.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| All | Missing or invalid authentication | 401 authentication `ProblemDetails`. |
| GetRecipeCategoryCatalog, GetRecipeCategoryTypes | Authenticated non-admin caller | 403 `ProblemDetails`; authorization failure, not an empty catalog. |
| GetRecipeCategoryCatalog | Invalid `status`, `sortDirection`, `page`, or `pageSize` | 400 `ValidationProblem`; `errors` keyed by the invalid query field. |
| GetActiveRecipeCategoryOptions | No active categories | 200 with an empty array. |
| GetActiveRecipeCategoryOptions | Regular authenticated user | 200 with active categories only. |

None of these endpoints addresses an individual category, so `NotFound` does not apply.

## Open questions

- None. The status enum, name matching, default page size, and friendly type-label endpoint are defined above.
