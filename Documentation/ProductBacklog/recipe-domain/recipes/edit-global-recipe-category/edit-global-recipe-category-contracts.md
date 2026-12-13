---
status: draft
story: Documentation/ProductBacklog/recipe-domain/recipes/edit-global-recipe-category/edit-global-recipe-category-backend-us.md
---
# Contract: Edit a global recipe category

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Only admins edit global categories. An edit changes the name or type while preserving category identity and recipe assignments. Names are trimmed, required, at most 100 characters, and case-insensitively unique across every type and active or inactive category; duplicate checks exclude the edited category. | Target Story (`Documentation/ProductBacklog/recipe-domain/recipes/edit-global-recipe-category/edit-global-recipe-category-backend-us.md`, Ownership and scope; Lifecycle behavior; Validation and edge cases; Acceptance criteria) | Defines the mutation, access rule, invariants, and rejection cases. |
| The edit form sends the selected row's Name and Type; validation errors appear beside fields, and a failed edit preserves entered values and the current catalog filter. | `Documentation/ProductBacklog/recipe-domain/recipes/edit-global-recipe-category/edit-global-recipe-category-ui-us.md` (Lifecycle behavior; Validation and edge cases) | Requires field-addressable validation outcomes and informs the update response needed to refresh the row. |
| The admin catalog is `GET /api/recipe-categories` and its item shape is `RecipeCategoryCatalogItemDto`, with lifecycle status, assignment indicator, and item actions. | `Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-contracts.md` (Endpoints; DTOs; Action DTOs) | Reuses the catalog's route and item representation for the edited row rather than adding a competing edit-only response DTO. |
| The Type selector obtains stable enum IDs and friendly labels from `GET /api/recipe-categories/types`; the endpoint and `RecipeCategoryTypeOptionDto` are defined by the browse-catalog contract. | `Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-contracts.md` (Endpoints; DTOs) | Gives the edit form the same supported values and display labels as the create form. |
| The catalog includes active and inactive categories from every type, and names are unique across types and statuses. | `Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-backend-us.md` (Behavior; Acceptance criteria) | Confirms the scope of the edit-time duplicate check and the catalog item context. |
| New category names are trimmed, required, at most 100 characters, unique case-insensitively across type/status, and type must be supported. Create requests use the string enum ID returned by the shared type-options endpoint. | `Documentation/ProductBacklog/recipe-domain/recipes/create-global-recipe-category/create-global-recipe-category-backend-us.md` (Lifecycle behavior; Validation and edge cases); `Documentation/ProductBacklog/recipe-domain/recipes/create-global-recipe-category/create-global-recipe-category-contracts.md` (DTOs; Request validation) | Keeps shared write validation and type wire representation aligned with create. |
| Recipe categories are admin-maintained catalog entities with required Name (maximum 100 characters), Type (`Events`, `Cuisine`, `Course`, `MealType`, or `CookingMethod`), and references from Recipes. | `Documentation/MVP/Domain.md` (Recipe Category fields, relationships, and rules) | Grounds the editable fields and the need to preserve recipe references. |
| The current entity exposes Name and Type, while its domain validator checks name presence/length and defined enum values. The entity has no lifecycle status or update method; no recipe-category feature endpoint or request validator exists yet. | `RecipeManager.API/Domain/Recipes/RecipeCategory.cs`; `RecipeManager.API/Domain/Recipes/Validators/RecipeCategoryDomainValidator.cs`; `RecipeManager.API/Features` | Identifies current API/domain reuse and the gaps that remain open for the lifecycle-aware catalog contract. |
| Existing update endpoints use authenticated `PUT` routes keyed by the resource ID; update handlers return `204 No Content` in the Units and Ingredient Category slices. | `RecipeManager.API/Features/Units/Command/UpdateUnit/UpdateUnitEndpoint.cs`; `RecipeManager.API/Features/Ingredients/Command/RenameIngredientCategory/RenameIngredientCategoryEndpoint.cs` | Provides the established API method, route, authorization-policy, and update-response conventions to compare against the catalog response needs. |

## Endpoints

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| UpdateRecipeCategory | `PUT /api/recipe-categories/{categoryId}` | `RecipeManagerPolicy`; Admin role required by the handler | `categoryId` route Guid and `UpdateRecipeCategoryRequest` JSON body | `RecipeCategoryCatalogItemDto` with the updated item and its action flags | 200, 400, 401, 403, 404 | New |

The route reuses the catalog collection path and addresses one category by stable ID. A successful update changes only Name and/or Type; it preserves the ID, status, and recipe assignments. The response lets the catalog replace the row with the saved values. Authentication and the Admin role are both required; action flags do not replace backend authorization.

The edit form loads type choices from the shared `GET /api/recipe-categories/types` endpoint defined by the browse-catalog contract. The request's `Type` uses the enum-name string returned in the option's `Id`.

## DTOs

### `UpdateRecipeCategoryRequest`

| Field | Type | Nullable | Validation |
|---|---|---|---|
| `Name` | string | Yes at the transport boundary | Required after trimming; trim before validation and storage; maximum 100 characters after trimming; case-insensitively unique across every category type and lifecycle state, excluding the category in the route. |
| `Type` | string enum (`Events`, `Cuisine`, `Course`, `MealType`, `CookingMethod`) | Yes at the transport boundary | Required; must match an `Id` returned by `GET /api/recipe-categories/types`. |

The nullable transport fields allow missing or explicit `null` values to produce field validation errors rather than silently accepting a default enum value. The request contains the desired final Name and Type values; whether both must be sent for a one-field edit is unresolved below.

### `RecipeCategoryCatalogItemDto`

This is the item DTO from the browse-catalog contract, returned with the saved category values.

| Field | Type | Nullable | Notes |
|---|---|---|---|
| `Id` | Guid | No | Stable identity; unchanged by edit. |
| `Name` | string | No | Canonical trimmed category name. |
| `Type` | string enum (`Events`, `Cuisine`, `Course`, `MealType`, `CookingMethod`) | No | Stable type identifier. |
| `Status` | `RecipeCategoryStatus` (`Active`, `Inactive`) | No | Unchanged by edit. |
| `IsInUse` | bool | No | True when one or more Recipes reference this category; unchanged by edit. |
| `Actions` | `RecipeCategoryCatalogItemActionDto` | No | Item-level action availability for the Admin caller. |

### `RecipeCategoryCatalogItemActionDto`

| Field | Type | Nullable |
|---|---|---|
| `CanView` | bool | No |
| `CanEdit` | bool | No |
| `CanSoftDelete` | bool | No |
| `CanRestore` | bool | No |
| `CanPermanentlyDelete` | bool | No |

## Request validation

Add an API-owned validator for `UpdateRecipeCategoryRequest`. The API remains authoritative. The UI may mirror these rules in a UI-owned validator for client-side feedback; do not share validator classes between API and UI.

- `Name`: reject null, empty, or whitespace-only values. Trim before applying the length and uniqueness rules, and persist the trimmed value.
- `Name`: reject a trimmed value longer than 100 characters.
- `Name`: reject a trimmed value matching any other category, case-insensitively, regardless of type or lifecycle status. Exclude the category identified by `categoryId`.
- `Type`: reject missing, null, or unsupported values. Do not rely on an enum's default value to represent a submitted type.
- Return field-level validation errors keyed by `Name` or `Type`.

## Action DTOs

The update response includes the item's `RecipeCategoryCatalogItemActionDto`.

### `RecipeCategoryCatalogItemActionDto`

| Field | Condition for `true` |
|---|---|
| `CanView` | Caller has the Admin role and receives this catalog item. |
| `CanEdit` | Caller has the Admin role. Editing is not restricted by category status in the target Story. |
| `CanSoftDelete` | Caller has the Admin role and `Status = Active`. |
| `CanRestore` | Caller has the Admin role and `Status = Inactive`. |
| `CanPermanentlyDelete` | Caller has the Admin role, `Status = Inactive`, and `IsInUse = false`. |

These flags guide the UI. They do not replace backend authorization or lifecycle checks.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| All | Missing or invalid authentication | 401 authentication `ProblemDetails`. |
| UpdateRecipeCategory | Authenticated non-admin caller | 403 `ProblemDetails`; authorization failure, with no category change. |
| UpdateRecipeCategory | No category exists for `categoryId` | 404 `ProblemDetails`; no category change. |
| UpdateRecipeCategory | `Name` is missing, blank after trimming, longer than 100 characters after trimming, or duplicates another category name across any type/status | 400 `ValidationProblem`; `errors.Name` contains the relevant reason. |
| UpdateRecipeCategory | `Type` is missing, null, or unsupported | 400 `ValidationProblem`; `errors.Type` contains the relevant reason. |

## Open questions

- The target Story allows changing either Name or Type but does not state whether the update is full replacement or partial. This draft uses `PUT` and includes both final values; confirm this request behavior.
- The target UI Story requires the row to refresh in place, but does not say whether the API returns the updated item or `204 No Content`. This draft returns the catalog item; confirm the response choice against the existing update endpoint convention.
