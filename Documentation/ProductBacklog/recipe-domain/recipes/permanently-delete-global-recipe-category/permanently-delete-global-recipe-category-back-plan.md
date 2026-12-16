---
status: draft
story: Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-backend-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-contracts.md]
---
# Backend plan: Permanently delete a global recipe category (backend)

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Inactive, unassigned categories may be permanently deleted by admins; assigned or active categories and regular-user requests must leave data unchanged. | Target Story: `Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-backend-us.md` (Ownership and scope; Lifecycle behavior; Acceptance criteria) | Defines the operation’s allowed state and its required outcomes. |
| `DELETE /api/recipe-categories/{categoryId}/permanent`, no body, 204 on success, 404 when missing, and field-keyed validation failures for active or assigned categories. | Approved contract: `Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-contracts.md` (Endpoints; Request validation; Error cases) | Settles the endpoint and error contract; implementation must not redefine it. |
| Recipe Categories are Recipes-context catalog entities; a category may classify multiple Recipes, and a Recipe may reference multiple categories. | `Documentation/MVP/Domain.md` (Recipe Category: Relationships and Rules) | Grounds the assignment guard and confirms no new domain relationship is needed. |
| Recipe categories belong to the Recipes module; module code follows vertical slices. | `Documentation/ADR/0001-modular-monolith-module-boundaries.md` (Modules; Enforcement) | Confirms operation ownership and slice placement. |
| API uses Minimal APIs, `IAppDbContext`, authorization policies, FluentValidation, and integration tests. | `.github/copilot-instructions.md`; `.github/instructions/backend.instructions.md` | Sets the required backend architecture and verification conventions. |
| Existing Recipe Category route/group, command, authorization, and validation patterns. | `RecipeManager.API/Features/RecipeCategories/RecipeCategoriesGroup.cs`; `RecipeManager.API/Features/RecipeCategories/Command/UpdateRecipeCategory/`; `RecipeManager.API/Program.cs` | Identifies existing route, policy, and handler-registration conventions to reuse. |
| Permanent-delete handler and endpoint patterns, including admin authorization, 404-before-validation ordering, validation problems, and 204 responses. | `RecipeManager.API/Features/Ingredients/Command/HardDeleteIngredientCategory/`; `RecipeManager.API/Features/ShoppingListCategories/Command/PermanentlyDeleteShoppingListCategory/` | Provides existing API conventions for this operation without expanding its scope. |

## Scope
Add only the Recipe Category permanent-delete operation. It removes an inactive category only when no Recipe references it. Keep the approved route, status codes, and validation response shape. Do not change create, update, soft-delete, restore, catalog, or UI behavior.

## Domain and data changes
Reuse `RecipeCategory.Status` and the existing many-to-many Recipe/category relationship (`RecipeToRecipeCategory`). Check assignments through Recipes before removing the category. No entity, EF configuration, migration, or seed-data change is planned.

## Endpoints
See the approved [contract](permanently-delete-global-recipe-category-contracts.md) for the endpoint and full HTTP contract.

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | Add a focused delete command handler and policies. Check Admin authorization first, load the category and return not found if absent, then validate `Inactive` status and absence of Recipe assignments with `BaseValidator<T>` field errors keyed by `CategoryId`. Do not mutate or save on failure; remove and save only after all checks pass. | `RecipeManager.API/Features/RecipeCategories/Command/PermanentlyDeleteRecipeCategory/` | - | AC-1, AC-2, AC-3 |
| B-2 | Map the approved DELETE route using the Recipe Categories group, return 204 on success, document the contract’s problem responses, and register the handler in the existing API service registration. Build with `dotnet build RecipeManager.API/RecipeManager.API.csproj --no-restore`. | `RecipeManager.API/Features/RecipeCategories/RecipeCategoriesGroup.cs`; new operation endpoint; `RecipeManager.API/Program.cs` | B-1 | AC-1, AC-2, AC-3 |
| B-3 | Add integration coverage for successful removal; assigned-category rejection with a reason and unchanged category/assignment; active-category rejection with unchanged category; regular-user rejection with unchanged category; and the contract’s missing-category response. Run `dotnet test RecipeManager.Tests/RecipeManager.Integration.Tests.csproj --no-restore --filter "FullyQualifiedName~PermanentlyDeleteRecipeCategoryTests"`. | `RecipeManager.Tests/CoreApi/RecipeCategories/PermanentlyDeleteRecipeCategoryTests.cs` | B-2 | AC-1, AC-2, AC-3 |

## Test plan
| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|
| integration | Admin deletes an inactive, unassigned category: HTTP 204 and category absent from persisted catalog. | AC-1 | B-3 |
| integration | Admin attempts to delete an assigned category: HTTP 400 with a `CategoryId` reason; category and Recipe assignment remain persisted. | AC-2 | B-3 |
| integration | Admin attempts to delete an active category: HTTP 400 with a `CategoryId` error; category remains persisted. | AC-3 | B-3 |
| integration | Regular user attempts deletion: HTTP 403; category remains persisted. | AC-3 | B-3 |
| integration | Admin targets a missing category: HTTP 404 and no data change. | Contract error case | B-3 |

## Risks and open questions
- None.
