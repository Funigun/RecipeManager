---
status: approved
story: Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-backend-us.md
---
# Contract: Permanently delete a global recipe category

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Only admins may permanently delete inactive categories; deletion is allowed only when no Recipes are assigned. Assigned categories remain unchanged and the admin receives a reason; active categories and regular-user requests do not change the category. | Target Story (`Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-backend-us.md`, Ownership and scope; Lifecycle behavior; Acceptance criteria) | Defines the operation's access rule, preconditions, and failure behavior. |
| Permanent delete is available only for inactive, unassigned categories; it uses a distinct confirmation dialog, removes a successfully deleted row from the catalog, and shows why a failed deletion was blocked. | `Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-ui-us.md` (Ownership and scope; Lifecycle behavior; Acceptance criteria) | Determines the item action condition and the success/failure behavior the UI needs. |
| Permanent deletion uses a distinct `DELETE /api/recipe-categories/{categoryId}/permanent` route; an attempt to delete an active category returns `400 ValidationProblem`. | User-confirmed contract decisions | Resolves the route collision with soft deletion and the active-category error outcome. |
| Recipes may reference multiple Recipe Categories; recipe categories are admin-maintained and belong to the Recipes feature context. | `Documentation/MVP/Domain.md` (Recipe Category, Relationships and Rules) | Grounds the deletion guard in the Recipe-to-Category relationship and identifies the aggregate's owner. |
| A Recipe's category references must exist; categories are optional and cannot be duplicated on one Recipe. | `Documentation/ProductBacklog/recipe-domain/recipes/prd.md` (R-50 — Recipe ownership, ingredients, and categories) | Confirms recipe assignments are references that the deletion guard must preserve. |
| The recipe-category API uses `RecipeManagerPolicy` and Admin-role authorization in its handlers; no permanent-delete endpoint exists yet. | `RecipeManager.API/Features/RecipeCategories/RecipeCategoriesGroup.cs`; existing category command endpoints and policies | Establishes the authorization boundary for this new operation. |
| Existing permanent category deletion uses an authenticated DELETE, returns 204 on success, returns 404 for a missing category, and reports state/assignment failures as field-keyed validation problems; API request validation uses `BaseValidator<T>`. | `RecipeManager.API/Features/Ingredients/Command/HardDeleteIngredientCategory/HardDeleteIngredientCategoryEndpoint.cs`, `HardDeleteIngredientCategoryPolicies.cs`, `HardDeleteIngredientCategoryCommand.cs`; `RecipeManager.API/Features/ShoppingListCategories/Command/PermanentlyDeleteShoppingListCategory/PermanentlyDeleteShoppingListCategoryEndpoint.cs`; `RecipeManager.API/Features/RecipeCategories/Command/CreateRecipeCategory/CreateRecipeCategoryPolicies.cs`; `RecipeManager.API/Features/RecipeCategories/Command/UpdateRecipeCategory/UpdateRecipeCategoryPolicies.cs` | Provides established HTTP, error, authorization, and API-owned validation conventions for this operation. |

## Endpoints

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| PermanentlyDeleteRecipeCategory | `DELETE /api/recipe-categories/{categoryId}/permanent` | `RecipeManagerPolicy`; Admin role required by the handler | `categoryId` route Guid; no body | Empty response (`204 No Content`) | 204, 400, 401, 403, 404 | New |

The permanent-delete route is distinct from the soft-delete route. A successful deletion removes the category from the catalog; the UI refreshes it using the existing catalog contract. No success-response DTO is added.

## DTOs

### `PermanentlyDeleteRecipeCategory` request

There is no request body DTO. The route parameter is:

| Field | Type | Nullable | Validation |
|---|---|---|---|
| `categoryId` | Guid | No | Must identify an existing category; a missing category returns 404. The category must be inactive and have no Recipe assignments; otherwise the operation is rejected without changing the category or assignments. |

There is no response DTO. The subsequent catalog refresh uses the existing catalog contract.

## Request validation

Add an API-owned FluentValidation validator for the deletion command or request carrying `categoryId`, following the API's `BaseValidator<T>` pattern. The API remains authoritative. The UI may mirror the availability checks in a UI-owned validator or action state; do not share validator classes between API and UI.

- Resolve a missing `categoryId` to 404 before applying lifecycle/assignment validation.
- Reject a category unless its status is `Inactive`.
- Reject a category if one or more Recipes reference it.
- Return field-level validation errors keyed by `CategoryId`; for an assigned category, include the reason permanent deletion is blocked.
- Do not delete the category or alter its Recipe assignments when validation fails.

## Action DTOs

This endpoint returns no action DTO. The UI's subsequent catalog refresh uses the existing catalog contract; its action DTOs are outside this operation's scope.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| PermanentlyDeleteRecipeCategory | Missing or invalid authentication | 401 authentication `ProblemDetails`. |
| PermanentlyDeleteRecipeCategory | Authenticated non-admin caller | 403 `ProblemDetails`; authorization failure, with no category or assignment change. |
| PermanentlyDeleteRecipeCategory | No category exists for `categoryId` | 404 `ProblemDetails`; no category or assignment change. |
| PermanentlyDeleteRecipeCategory | Category is active | 400 `ValidationProblem`; `errors.CategoryId` explains that the category is not in the required state; no change. |
| PermanentlyDeleteRecipeCategory | Category is assigned to one or more Recipes | 400 `ValidationProblem`; `errors.CategoryId` explains that the category is in use and cannot be permanently deleted; no category or assignment change. |

## Open questions

- None.
