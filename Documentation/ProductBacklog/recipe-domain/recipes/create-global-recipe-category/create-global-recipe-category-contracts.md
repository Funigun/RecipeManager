---
status: approved
story: Documentation/ProductBacklog/recipe-domain/recipes/create-global-recipe-category/create-global-recipe-category-backend-us.md
---
# Contract: Create a global recipe category

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Only administrators may create a global category; successful creation makes it active and available for recipes. Names are trimmed, required, at most 100 characters, and case-insensitively unique across all types and statuses; the type must be supported. | Target Story (`Documentation/ProductBacklog/recipe-domain/recipes/create-global-recipe-category/create-global-recipe-category-backend-us.md`, Ownership and scope; Lifecycle behavior; Validation and edge cases; Acceptance criteria) | Defines the create operation's authorization, initial state, request rules, and validation outcomes. |
| The create form provides Name and a required Type selector with Events and occasions, Cuisine, Course, Meal Type, and Cooking method; field errors appear beside the field. | `Documentation/ProductBacklog/recipe-domain/recipes/create-global-recipe-category/create-global-recipe-category-ui-us.md` (Lifecycle behavior; Validation and edge cases) | Confirms the UI needs field-addressable API validation and the matching type choices. |
| The category is added inline, and after success the user stays in the catalog; the create response only needs to report success. | User-confirmed requirement; `Documentation/ProductBacklog/recipe-domain/recipes/create-global-recipe-category/create-global-recipe-category-ui-us.md` (Ownership and scope; Acceptance criteria) | Avoids returning a catalog item or action DTO solely to navigate or update a separate detail view. |
| The catalog includes active and inactive categories across every type; names are unique across all types and statuses. | `Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-backend-us.md` (Behavior; Acceptance criteria) | Keeps create-time uniqueness consistent with the shared catalog and its lifecycle. |
| The catalog is loaded from `GET /api/recipe-categories`. | `Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-contracts.md` (Endpoints) | The UI refreshes the existing catalog after creation instead of using a create-response item DTO. |
| The Type selector obtains stable enum IDs and friendly labels from `GET /api/recipe-categories/types`; the endpoint and `RecipeCategoryTypeOptionDto` are defined by the browse-catalog contract. | `Documentation/ProductBacklog/recipe-domain/recipes/browse-global-recipe-category-catalog/browse-global-recipe-category-catalog-contracts.md` (Endpoints; DTOs) | Gives the create form a single backend source for supported type values and display labels. |
| Recipe categories are maintained by admins in the Recipes feature context. | `Documentation/MVP/Domain.md` (Recipe Category aggregate, Rules) | Confirms the aggregate's domain ownership and admin-maintained scope. |
| The supported `RecipeCategoryType` values are `Events`, `Cuisine`, `Course`, `MealType`, and `CookingMethod`; the existing domain validator checks that the name is present and within 100 characters and that the type is defined. | `RecipeManager.API/Domain/Recipes/Enums/RecipeCategoryType.cs`; `RecipeManager.API/Domain/Recipes/Validators/RecipeCategoryDomainValidator.cs` | Anchors the request type values and avoids conflicting with existing domain validation. |
| Existing category creation uses authenticated Minimal API POST endpoints, handler-level admin authorization, `201 Created`, and field-level validation problems. | `RecipeManager.API/Features/Ingredients/Command/CreateIngredientCategory/CreateIngredientCategoryEndpoint.cs`, `CreateIngredientCategoryPolicies.cs`; `RecipeManager.API/Features/MealCategories/Command/CreateMealCategory/CreateMealCategoryEndpoint.cs`, `CreateMealCategoryPolicies.cs` | Reuses established API authentication, authorization, creation, and validation conventions. |

## Endpoints

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| CreateRecipeCategory | `POST /api/recipe-categories` | `RecipeManagerPolicy`; Admin role required by the handler | `CreateRecipeCategoryRequest` JSON body | `201 Created`; empty response body, no `Location` header | 201, 400, 401, 403 | New |

The route shares the collection path used by the catalog endpoint. On success, the UI stays on the catalog and refreshes its current results to show the newly created active category. No create-response item or action DTO is returned.

The create form loads type choices from the shared `GET /api/recipe-categories/types` endpoint defined by the browse-catalog contract. The request's `Type` uses the enum-name string returned in the option's `Id`.

## DTOs

### `CreateRecipeCategoryRequest`

| Field | Type | Nullable | Validation |
|---|---|---|---|
| `Name` | string | Yes at the transport boundary | Required after trimming; trim before validation and storage; maximum 100 characters after trimming; case-insensitively unique across every category type and lifecycle state. |
| `Type` | string enum (`Events`, `Cuisine`, `Course`, `MealType`, `CookingMethod`) | Yes at the transport boundary | Required; must match an `Id` returned by `GET /api/recipe-categories/types`. |

Nullability at the transport boundary allows omitted or explicit `null` values to produce field validation errors rather than silently accepting a default enum value.

## Request validation

Add an API-owned FluentValidation validator for `CreateRecipeCategoryRequest`, following the API's `BaseValidator<T>` pattern. The API remains authoritative. The UI may mirror simple checks in a UI-owned validator; do not share validator classes between API and UI.

- `Name`: reject null, empty, or whitespace-only values. Trim before applying the length and uniqueness rules, and persist the trimmed value.
- `Name`: reject a trimmed value longer than 100 characters.
- `Name`: reject a trimmed value that matches an existing category using case-insensitive comparison, regardless of type or lifecycle state.
- `Type`: reject missing, null, or unsupported values. Do not rely on an enum's default value to represent a submitted type.
- Return field-level validation errors keyed by `Name` or `Type`, so the UI can show the reason beside the relevant field.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| CreateRecipeCategory | Missing or invalid authentication | 401 authentication `ProblemDetails`. |
| CreateRecipeCategory | Authenticated non-admin caller | 403 `ProblemDetails`; authorization failure, with no catalog change. |
| CreateRecipeCategory | `Name` is missing, blank after trimming, longer than 100 characters after trimming, or duplicates an existing name across any type/status | 400 `ValidationProblem`; `errors.Name` contains the relevant reason. |
| CreateRecipeCategory | `Type` is missing, null, or unsupported | 400 `ValidationProblem`; `errors.Type` contains the relevant reason. |

`NotFound` does not apply because creation does not address an existing category.

## Open questions

- None. Creation returns an empty `201 Created` response, and the UI refreshes the catalog list.
