---
status: approved
story: Documentation/ProductBacklog/recipe-domain/recipes/soft-delete-global-recipe-category/soft-delete-global-recipe-category-backend-us.md
---
# Contract: Soft-delete a global recipe category

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Only administrators can soft-delete active categories; the category becomes inactive and existing recipe assignments remain valid and unchanged. | Target Story (`Documentation/ProductBacklog/recipe-domain/recipes/soft-delete-global-recipe-category/soft-delete-global-recipe-category-backend-us.md`, Ownership and scope; Lifecycle behavior; Acceptance criteria) | Defines authorization, the lifecycle transition, and the invariant for assignments. |
| After confirmation, successful deletion marks the row inactive in place; the catalog refreshes. On failure, the catalog stays unchanged and the dialog stays open for retry or cancel. | `Documentation/ProductBacklog/recipe-domain/recipes/soft-delete-global-recipe-category/soft-delete-global-recipe-category-ui-us.md` (Lifecycle behavior; Acceptance criteria) | Defines the UI's success refresh and how it must handle failure. |
| The category route is `/api/recipe-categories/{categoryId}`; the category API uses `RecipeManagerPolicy` at the endpoint and Admin-role authorization in its handler. There is no existing recipe-category soft-delete endpoint or route-ID validator. | `RecipeManager.API/Features/RecipeCategories/RecipeCategoriesGroup.cs`; existing category command endpoints and policies | Reuses the established route and authorization boundary and identifies this operation as new. |
| Existing API soft-delete endpoints use `DELETE` on a resource route and return `204 No Content`. `SoftDeleteIngredientCategoryValidationPolicy` requires an active category and reports an invalid state as a field-keyed validation problem with the message “The category is not in the required state for this operation.” | `RecipeManager.API/Features/Ingredients/Command/SoftDeleteIngredientCategory/SoftDeleteIngredientCategoryEndpoint.cs`, `SoftDeleteIngredientCategoryPolicies.cs`; `RecipeManager.API/Features/ShoppingListCategories/Command/SoftDeleteShoppingListCategory/SoftDeleteShoppingListCategoryEndpoint.cs` | Provides the chosen method, success response, and repeat-request validation behavior. |
| An already-inactive category returns `400 ValidationProblem`. | User-confirmed contract decision | Resolves the repeated soft-delete outcome. |

## Endpoints

| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| SoftDeleteRecipeCategory | `DELETE /api/recipe-categories/{categoryId}` | `RecipeManagerPolicy`; Admin role required by the handler | `categoryId` route `Guid`; no request body | `204 No Content`; no response body | 204, 400, 401, 403, 404 | New |

The successful operation marks the active category inactive and leaves its identity and recipe assignments unchanged. The UI refreshes the admin catalog to display the inactive row; the existing catalog contract defines that response.

## DTOs

### Request

There is no request-body DTO. The route parameter `categoryId` is a required `Guid`.

### Response

There is no response DTO. Success returns `204 No Content`. The subsequent catalog refresh uses the existing catalog contract.

## Request validation

No API-owned FluentValidation request validator is needed for a bodyless request. Route binding requires `categoryId` to parse as a `Guid`; an invalid route value produces a framework `400` request-binding error.

The handler must enforce the active-category precondition before changing status. A category that is already inactive returns `400 ValidationProblem`, keyed by `CategoryId`, with the message “The category is not in the required state for this operation.” API authorization and lifecycle checks remain authoritative.

## Action DTOs

This endpoint returns no action DTO. The UI's subsequent catalog refresh uses the existing catalog contract; its action DTOs are outside this operation's scope.

## Error cases

| Endpoint | Case | Shape |
|---|---|---|
| SoftDeleteRecipeCategory | Missing or invalid authentication | 401 authentication `ProblemDetails`. |
| SoftDeleteRecipeCategory | Authenticated non-admin caller | 403 `ProblemDetails`; no category or assignment changes. |
| SoftDeleteRecipeCategory | No category exists for `categoryId` | 404 `ProblemDetails`; no changes. |
| SoftDeleteRecipeCategory | `categoryId` cannot be bound as a `Guid` | 400 framework request-binding error. |
| SoftDeleteRecipeCategory | Category is already inactive | 400 `ValidationProblem`; `errors.CategoryId` says, “The category is not in the required state for this operation.” No category or assignment changes. |

## Open questions

- None.
