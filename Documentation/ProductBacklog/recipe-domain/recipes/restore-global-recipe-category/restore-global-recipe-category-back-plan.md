---
status: draft
story: Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-backend-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-contracts.md]
---
# Backend plan: Restore a global recipe category

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Restore is admin-only; success activates the category without changing recipe assignments. | `Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-backend-us.md`, Ownership and scope; Lifecycle behavior; Acceptance criteria | Defines the operation’s permission, state transition, and assignment invariant. |
| POST route, 204 response, error behavior, and inactive-only rule. | `Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-contracts.md`, Endpoints; Request validation; Error cases | Settles the API boundary and all expected failure outcomes. |
| Recipe Category is an admin-maintained Recipes catalog entity, referenced by Recipes. | `Documentation/MVP/Domain.md`, § Recipe Category | Confirms existing domain ownership and relationship; guides the no-schema-change scope. |
| Recipes owns recipe categories; module interactions follow the documented boundaries. | `Documentation/ADR/0001-modular-monolith-module-boundaries.md`, Decision | Keeps the operation in the existing Recipes context. |
| Vertical slices, `IAppDbContext`, authorization, validation, and testing conventions. | `.github/copilot-instructions.md`; `.github/instructions/backend.instructions.md` | Sets repository-wide and backend implementation constraints for the planned slice. |
| Existing category routes, status/catalog behavior, handler registration, and test fixtures. | `RecipeManager.API/Features/RecipeCategories/RecipeCategoriesGroup.cs`; `UpdateRecipeCategoryCommand.cs`; `GetRecipeCategoryCatalogQuery.cs`; `RecipeManager.API/Program.cs`; `RecipeManager.Tests/CoreApi/RecipeCategories/RecipeCategoryCatalogTests.cs` | Identifies what is already present and where the new operation fits. |
| Existing restore endpoint and handler conventions. | `RecipeManager.API/Features/Ingredients/Command/RestoreIngredientCategory/`; `RecipeManager.API/Features/ShoppingListCategories/Command/RestoreShoppingListCategory/` | Reference only for bodyless POST mapping and authorization → lookup → state-check ordering. |

## Scope
Add the API operation that restores one inactive global recipe category. Only an administrator may perform it. A successful restore makes the category available through active category options and leaves its existing recipe assignments untouched.

Out of scope: other category lifecycle operations, UI work, catalog contract changes, and changes to recipe assignments or category fields.

## Domain and data changes
`RecipeCategory` already has an `Active`/`Inactive` status and recipe references. Add a domain method to mark the category active. Do not change the entity schema, EF configuration, or migrations; do not alter category assignments.

## Endpoints
Use the approved [restore contract](restore-global-recipe-category-contracts.md). It defines `POST /api/recipe-categories/{categoryId}/restore`, no request body, `204 No Content` on success, and the 400/401/403/404 outcomes.

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | Add `RecipeCategory.Restore()` to apply the active state without touching recipe assignments. Keep existing status and persistence mappings. | `RecipeManager.API/Domain/Recipes/RecipeCategory.cs` | - | AC-1 |
| B-2 | Add the restore command handler and Admin authorization policy; register the handler. Enforce authorization → category lookup (404) → inactive-state check (400 with `errors.CategoryId`) → restore and save. Return no success payload. | `RecipeManager.API/Features/RecipeCategories/Command/RestoreRecipeCategory/`; `RecipeManager.API/Program.cs` | B-1 | AC-1, AC-2 |
| B-3 | Add the restore route constant and map the bodyless POST endpoint with the API authentication policy, typed 204 result, and documented contract problem responses. Build the API with `dotnet build RecipeManager.API\RecipeManager.API.csproj --no-restore`. | `RecipeManager.API/Features/RecipeCategories/RecipeCategoriesGroup.cs`; `RecipeManager.API/Features/RecipeCategories/Command/RestoreRecipeCategory/RestoreRecipeCategoryEndpoint.cs` | B-2 | AC-1, AC-2 |
| B-4 | Add focused integration tests for administrator success, preserved assignments and active options; regular-user denial with unchanged state; and contract error cases. Run `dotnet test RecipeManager.Tests\RecipeManager.Integration.Tests.csproj --filter "FullyQualifiedName~RecipeManager.Integration.Tests.CoreApi.RecipeCategories.RestoreRecipeCategoryTests"`. | `RecipeManager.Tests/CoreApi/RecipeCategories/RestoreRecipeCategoryTests.cs` | B-3 | AC-1, AC-2 |

## Test plan
| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|
| integration | Admin posts restore for an inactive category: response is 204 with no body, stored status is active, active options include it, and its existing recipe assignment remains. | AC-1 | B-4 |
| integration | Regular user receives 403; the category remains inactive and its assignments remain unchanged. | AC-2 | B-4 |
| integration | Unauthenticated request returns 401; missing category returns 404; restoring an already-active category returns 400 with a `CategoryId` error. Failure cases make no state change. | Contract error cases | B-4 |

## Risks and open questions
- None. The approved contract settles the route, response, authorization, state validation, and errors.
