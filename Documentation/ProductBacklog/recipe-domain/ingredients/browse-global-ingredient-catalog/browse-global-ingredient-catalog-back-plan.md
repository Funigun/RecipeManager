---
status: draft
story: Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-backend-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-contracts.md]
---
# Backend plan: Browse global ingredient catalog (backend)

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Six backend acceptance criteria and behavior for admin-only access, filters, sorting, page sizes, and recipe-reference state. | [Backend Story](browse-global-ingredient-catalog-backend-us.md), Acceptance criteria and Behavior | Defines required query behavior and complete test coverage. |
| Approved `GET /api/global-ingredients` route, request defaults and validation, response DTOs, filter semantics, action flags, and error mapping. | [Approved contract](browse-global-ingredient-catalog-contracts.md), Endpoints, DTOs, Request validation, Action DTOs, Error cases | Governs this endpoint; do not redefine its API. |
| Catalog columns and unavailable Edit/Archive actions on Archived rows; Delete availability from recipe references. | [UI Story](browse-global-ingredient-catalog-ui-us.md), Behavior and Acceptance criteria | Provides the row fields and action-state requirements reflected in the approved response contract. |
| “Only administrators can access the create flow.” | `Documentation/ProductBacklog/recipe-domain/ingredients/create-global-ingredient/create-global-ingredient-ui-us.md`, Ownership and scope | Supports the collection-level `CanAdd` action in the approved contract. |
| “Archived global ingredients cannot be edited.” | `Documentation/ProductBacklog/recipe-domain/ingredients/edit-global-ingredient/edit-global-ingredient-backend-us.md`, Ownership and scope | Supports `CanEdit = false` for Archived rows. |
| “Only administrators can archive global ingredients”; “An archived ingredient cannot be archived again.” | `Documentation/ProductBacklog/recipe-domain/ingredients/archive-global-ingredient/archive-global-ingredient-backend-us.md`, Ownership and Lifecycle behavior | Supports the Admin action rules and `CanArchive = false` for Archived rows. |
| “An ingredient may be deleted while Active or Archived, but only when no recipe ingredient entries reference it.” | `Documentation/ProductBacklog/recipe-domain/ingredients/permanently-delete-global-ingredient/permanently-delete-global-ingredient-backend-us.md`, Ownership and scope | Supports the reference indicator and permanent-delete action state for either status. |
| **AC-28:** classification and shopping-list categories remain separate and neither substitutes for the other. | `Documentation/ProductBacklog/recipe-domain/ingredients/keep-ingredient-classification-separate/keep-ingredient-classification-separate-us.md`, AC-28 | Keeps the two independent filters and corresponding response fields distinct. |
| Global Ingredient has a name, status, primary unit, one shopping-list category, zero or more classification categories, and may be referenced by recipe ingredient entries. | `Documentation/MVP/Domain.md`, Global Ingredient Aggregate > Fields, Relationships, Rules; Ingredient Classification Category and Shopping-List Category sections | Establishes data relationships and permits deprecated category assignments to remain queryable. |
| Existing query convention: Admin authorization policy, API-owned FluentValidation, `AsNoTracking`, projection, and paging. | `RecipeManager.API/Features/Ingredients/Query/GetIngredientCategories` and `RecipeManager.API/Features/ShoppingListCategories/Query/GetShoppingListCategories` | Guides implementation in the current API without changing existing category endpoints. |
| Vertical-slice endpoint and handler structure; module-boundary direction. | `.github/instructions/backend.instructions.md`; `RecipeManager.API/Features/Units/Query/GetAllUnits`; `Documentation/ADR/0001-modular-monolith-module-boundaries.md` (Proposed) | Guides route, handler, authorization, cancellation, and persistence planning. |

## Scope
Add the Admin-only, read-only catalog query at the route and with the request/response defined in the approved contract. Add dedicated unpaged option endpoints for ingredient-classification and shopping-list categories; include active and inactive categories while preserving the existing active-only shopping-list assignment endpoint. This slice does not implement create, edit, archive, or delete operations, UI behavior, domain changes, or schema changes.

## Defaults applied
- Use existing `GlobalIngredient`, unit, category, shopping-list category, and recipe relationships; the current model has the data needed for this read and requires no migration.
- Use the contract's defaults (`status=active`, `sortBy=name`, `sortDirection=asc`, `page=1`, `pageSize=10`) and normalize optional name whitespace before matching.
- Add `IngredientId` ascending as a final sort key when requested sort values tie, so page boundaries are deterministic. This is a reversible implementation default; it does not change the requested primary ordering.
- Keep both category catalogs distinct. Return all active and inactive options from dedicated no-tracking queries so existing assignments remain filterable; preserve the active-only endpoint used for new shopping-list assignments.

## Domain and data changes
None. Use the current `GlobalIngredient` relationships to `PrimaryUnit`, `ShoppingListCategory`, and `Categories`. Compute recipe-reference state as a read-only existence check against recipe ingredient lines that reference the global ingredient. Do not write data or add migrations.

## Endpoints
Use the approved endpoint contract without redefining it: [browse-global-ingredient-catalog-contracts.md](browse-global-ingredient-catalog-contracts.md).

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| B-1 | Add the GlobalIngredients route group and `GetGlobalIngredientCatalog` endpoint/request/response/policy slice. Bind repeated category IDs and standard paging inputs; require `RecipeManagerPolicy`, enforce Admin authorization in the handler, and validate status, sort fields/direction, page, and page size per the contract. Keep authorization before validation and map validation failures to the documented 400 shape. | `RecipeManager.API/Features/GlobalIngredients/GlobalIngredientsGroup.cs`; `Query/GetGlobalIngredientCatalog/*` | - | AC-1, AC-5 |
| B-2 | Implement the no-tracking query and focused response projection. Apply status and name filters, OR matching within each selected category set, AND between filter types; include inactive category assignments in matches. Count before paging; sort by the contract's fields/directions using displayed names and Active-before-Archived status order. Return the contract's paging metadata, collection/item actions, and recipe-reference state. | `RecipeManager.API/Features/GlobalIngredients/Query/GetGlobalIngredientCatalog/*` | B-1 | AC-1, AC-2, AC-3, AC-4, AC-5, AC-6; R-02, R-22, R-33, R-38; Shopping Lists R-04 |
| B-3 | Add API integration tests for Admin/unauthenticated/non-Admin access, defaults and validation, filter combinations including inactive categories, each sort and direction, page sizes and metadata, empty results, response fields/action flags, referenced versus unreferenced ingredients, and both unpaged category option endpoints. Preserve the active-only shopping-list assignment endpoint. | `RecipeManager.Tests/CoreApi/GlobalIngredients/GetGlobalIngredientCatalogTests.cs`, `RecipeManager.API/Features/Ingredients/Query/GetIngredientCategoriesOptions`, `RecipeManager.API/Features/ShoppingListCategories/Query/GetShoppingListCategoriesOptions` | B-1, B-2 | AC-1, AC-2, AC-3, AC-4, AC-5, AC-6 |

## Test plan
| Level (unit / integration / architecture) | What is tested | Covers | Task |
|---|---|---|---|
| Integration | Admin sees Active by default; All/Active/Archived each return the right rows; unauthorized callers receive 401/403. | AC-1 | B-3 |
| Integration | Name uses trimmed, case-insensitive substring matching. | AC-2 | B-3 |
| Integration | Multiple selected IDs within each category filter match any; classification and shopping-list filters apply together; inactive assigned classification categories can be filtered. | AC-3; R-33; Shopping Lists R-04 | B-3 |
| Integration | Name, primary-unit name, shopping-list category name, and status sort in both directions; default is name ascending and Active precedes Archived ascending. | AC-4 | B-3 |
| Integration | Page sizes 5, 10, 25, and 50 work; omitted size defaults to 10; invalid sizes and non-positive pages return validation errors; count and total pages reflect the filtered set. | AC-5 | B-3 |
| Integration | Item has stable IDs/display fields and action flags; recipe references set `IsReferencedByRecipe` and disable permanent deletion, while unreferenced Active and Archived items permit it. Empty matches return a successful empty page. | AC-6 | B-3 |
| Integration | Both category option endpoints return all active and inactive category values without paging; the existing shopping-list assignment options remain active-only. | AC-3; R-33; Shopping Lists R-04 | B-3 |
| Build | Build the backend API after the query slice is added: `dotnet build RecipeManager.API\RecipeManager.API.csproj --no-restore`. | AC-1–AC-6 | B-1, B-2 |
| Integration | Run the focused API test group: `dotnet test RecipeManager.Tests\RecipeManager.Integration.Tests.csproj --filter "FullyQualifiedName~GetGlobalIngredientCatalogTests"`. | AC-1–AC-6 | B-3 |

## Risks and open questions
- No contract blockers: the adjacent contract is approved and has no open questions. The Story has no declared dependencies.
- ADR 0001 is marked Proposed. The current model exposes recipe ingredient lines through `Recipe.Ingredients`; if the proposed Catalog/Recipes boundary is adopted before implementation, confirm or add the appropriate read-only recipe-usage contract instead of coupling Catalog directly to Recipes.
