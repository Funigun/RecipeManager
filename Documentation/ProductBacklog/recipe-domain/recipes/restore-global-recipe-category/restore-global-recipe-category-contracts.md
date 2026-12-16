---
status: approved
story: Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-backend-us.md
---
# Contract: Restore a global recipe category

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Only administrators can restore inactive categories. A restored category becomes active and available for new recipe assignments, without changing existing assignments. | Target Story (`Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-backend-us.md`, Ownership and scope; Lifecycle behavior; Acceptance criteria) | Defines authorization, the allowed source and resulting states, and the assignment invariant. |
| Restore is available on inactive catalog rows; after success the row is marked active, existing assignments remain, and the catalog refreshes. | `Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-ui-us.md` (Ownership and scope; Lifecycle behavior; Acceptance criteria) | Defines the UI action's availability and the state the refreshed catalog must show. It does not specify the mutation response body. |
| No Recipe Category restore endpoint exists yet; category handlers use `RecipeManagerPolicy` and Admin-role authorization. | `RecipeManager.API/Features/RecipeCategories/RecipeCategoriesGroup.cs`; existing category command endpoints and policies | Establishes the authorization boundary for this new operation. |
| Existing category restore endpoints use a POST route ending in `/{categoryId}/restore`, require the API authentication policy, authorize admins, and reject a category that is not inactive. | `RecipeManager.API/Features/Ingredients/IngredientsGroup.cs`; `RecipeManager.API/Features/Ingredients/Command/RestoreIngredientCategory/RestoreIngredientCategoryEndpoint.cs`, `RestoreIngredientCategoryPolicies.cs`; `RecipeManager.API/Features/ShoppingListCategories/ShoppingListCategoriesGroup.cs`; `RecipeManager.API/Features/ShoppingListCategories/Command/RestoreShoppingListCategory/RestoreShoppingListCategoryEndpoint.cs`, `RestoreShoppingListCategoryCommand.cs` | Supports the restore route and wrong-state validation pattern. |
| Successful restore returns `204 No Content`; the UI refreshes the catalog. | User-confirmed contract decision | Resolves the success response using the refresh already required by the UI Story. |

## Endpoints

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| RestoreRecipeCategory | `POST /api/recipe-categories/{categoryId}/restore` | `RecipeManagerPolicy`; Admin role required by the handler | `categoryId` route Guid; no body | `204 No Content`; UI refreshes the catalog | 204, 400, 401, 403, 404 | New |

On success, the category becomes active and its recipe assignments remain unchanged. The UI refreshes the catalog using the existing catalog contract.

## DTOs

### Request

The request has no JSON body. `categoryId` is a required Guid route value. The endpoint returns no response DTO; the UI refreshes the catalog after success.

## Request validation

No body-field validator is needed. Add API-owned route/resource validation for the restore operation:

- Authorize the caller as an Admin before exposing category existence.
- Return `404 NotFound` if `categoryId` does not identify a category.
- Require the identified category to be inactive. If it is already active, return `400 ValidationProblem` with an `errors.CategoryId` reason that restore applies only to inactive categories.
- Do not validate or change the category name, type, or existing recipe assignments.

The API remains authoritative. No UI/API shared validator is needed.

## Action DTOs

The restore endpoint returns no action DTO. Catalog action DTOs are outside this operation's scope.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| RestoreRecipeCategory | Missing or invalid authentication | 401 authentication `ProblemDetails`. |
| RestoreRecipeCategory | Authenticated non-admin caller | 403 `ProblemDetails`; no category or assignment change. |
| RestoreRecipeCategory | No category exists for `categoryId` | 404 `ProblemDetails`; no change. |
| RestoreRecipeCategory | Category is already active | 400 `ValidationProblem`; `errors.CategoryId` explains that only inactive categories can be restored; no change. |

## Open questions

- None.
