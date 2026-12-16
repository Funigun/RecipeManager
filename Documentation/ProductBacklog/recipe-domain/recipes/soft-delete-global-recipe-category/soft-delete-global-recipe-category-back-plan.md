---
status: draft
story: Documentation/ProductBacklog/recipe-domain/recipes/soft-delete-global-recipe-category/soft-delete-global-recipe-category-backend-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/recipes/soft-delete-global-recipe-category/soft-delete-global-recipe-category-contracts.md]
---
# Backend plan: Soft-delete a global recipe category

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Authorization, lifecycle, assignment-preservation requirements, and acceptance criteria | Target Story: `Documentation\ProductBacklog\recipe-domain\recipes\soft-delete-global-recipe-category\soft-delete-global-recipe-category-backend-us.md` | Defines this slice's behavior and required coverage. |
| Approved route, HTTP results, active-state validation, and error cases | `Documentation\ProductBacklog\recipe-domain\recipes\soft-delete-global-recipe-category\soft-delete-global-recipe-category-contracts.md` | Settles the endpoint contract; this plan does not redefine it. |
| Recipe Category identity and its many-to-many relationship with Recipes | `Documentation\MVP\Domain.md`, Recipe Category section | Confirms category identity and recipe assignments are existing domain data to preserve. |
| Recipes owns recipe categories; module boundaries and reference direction | `Documentation\ADR\0001-modular-monolith-module-boundaries.md`, Modules and Data ownership and references | Keeps this work in the existing Recipes context and avoids changing references across modules. |
| Vertical-slice, persistence, authorization, validation, and verification conventions | `.github\copilot-instructions.md`, `.github\instructions\backend.instructions.md`, `.github\skills\backend-feature-slice\SKILL.md` | Defines the required API and handler patterns for the planned operation. |
| Existing category route, Admin-role policies, status model, assignment mapping, and active-options query | `RecipeManager.API\Features\RecipeCategories\RecipeCategoriesGroup.cs`; existing recipe-category command/policy/query files; `RecipeManager.API\Domain\Recipes\RecipeCategory.cs`; `RecipeManager.API\Persistance\Configuration\Recipes\RecipeCategoryConfiguration.cs`; `RecipeManager.API\Domain\Recipes\Recipe.cs` | Identifies reusable pieces and confirms status is already persisted, active options already exclude inactive rows, and assignments use the existing relationship. |

## Scope
Add the contracted admin-only `DELETE /api/recipe-categories/{categoryId}` operation. It changes an active category's status in place and leaves its ID and recipe assignments untouched. Reuse the existing active-category options filter so the inactive category is not offered for new selections. Do not change category catalog, create, update, restore, or permanent-delete behavior; do not add UI work or a data migration.

## Domain and data changes
Add a `RecipeCategory` domain method to mark the category inactive, and call it only after the handler has confirmed the category is active. Reuse `RecipeCategoryStatus.Inactive` and the existing `Status` column and check constraint; no EF configuration change or migration is needed. The command updates only category status, preserving the existing `RecipeToRecipeCategory` assignments.

## Endpoints
Use the approved contract: `DELETE /api/recipe-categories/{categoryId}`, endpoint name `SoftDeleteRecipeCategory`, `RecipeManagerPolicy`, and `204 No Content` on success. Route ID is a `Guid`; there is no body or response DTO. Return the contracted `400`, `401`, `403`, and `404` errors, including the field-keyed validation problem for an inactive category. See `soft-delete-global-recipe-category-contracts.md`.

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | Add a focused domain method that marks a recipe category inactive using its existing status enum. No persistence-model change is needed. | `RecipeManager.API\Domain\Recipes\RecipeCategory.cs` | - | AC-1 |
| B-2 | Add the soft-delete command, endpoint, Admin authorization policy, and active-category validation policy. Handler order: authorize, load by typed ID and return not found, validate active state, deactivate, save. Map the existing category resource route to `204 No Content`; register the handler using current API conventions. The status-only mutation must not alter recipe assignments. Validate with `dotnet build RecipeManager.API\RecipeManager.API.csproj --no-restore`. | `RecipeManager.API\Features\RecipeCategories\Command\SoftDeleteRecipeCategory\*`; `RecipeManager.API\Program.cs` | B-1 | AC-1, AC-2, AC-3 |
| B-3 | Add integration coverage for successful deletion and active-options exclusion, preservation of an existing recipe assignment, regular-user denial without changes, already-inactive validation, missing category, invalid route ID, and unauthenticated access. Run `dotnet test RecipeManager.Tests\RecipeManager.Integration.Tests.csproj --filter "FullyQualifiedName~SoftDeleteRecipeCategoryTests"`. | `RecipeManager.Tests\CoreApi\RecipeCategories\SoftDeleteRecipeCategoryTests.cs` | B-2 | AC-1, AC-2, AC-3 |

## Test plan
| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|
| Integration | Admin DELETE of an active category returns 204, persists inactive status, keeps the same category ID, and removes it from active options. | AC-1 | B-3 |
| Integration | A category already assigned to a recipe can be soft-deleted; after reload, the assignment still references the same category and remains intact. | AC-2 | B-3 |
| Integration | A regular user receives 403; category status and recipe assignments remain unchanged. | AC-3 | B-3 |
| Integration | Inactive category returns the contracted `400 ValidationProblem` keyed by `CategoryId`; nonexistent category returns 404; invalid Guid binding returns 400; unauthenticated request returns 401. | Contract error cases | B-3 |

## Risks and open questions
- None.
