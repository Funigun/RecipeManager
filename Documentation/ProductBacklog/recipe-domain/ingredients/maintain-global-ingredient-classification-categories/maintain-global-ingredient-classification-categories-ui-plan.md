---
status: draft
story: Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-contracts.md]
---
# UI plan: Maintain global ingredient classification categories

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Target story | `Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-us.md` | Defines AC-48–AC-54, lifecycle, authorization, inline edits and catalog controls. No story dependencies are declared. |
| Approved contract | `Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-contracts.md` | Defines the API, action flags, status transitions, validation and error shapes. |
| Classification separation story | `Documentation/ProductBacklog/recipe-domain/ingredients/keep-ingredient-classification-separate/keep-ingredient-classification-separate-us.md` — AC-28: classification categories and shopping-list categories remain separate and neither substitutes for the other. | Prevents use of shopping-list category data for this catalog. |
| UI architecture | `.github/instructions/blazor.instructions.md` | Defines slice ownership, API boundaries, localization and responsive behavior. |
| Existing UI | `RecipeManager.UI/Features/Ingredients/Categories/IngredientCategoriesPage.razor`, `RecipeManager.UI/Layout/MainLayout.razor`, `RecipeManager.UI/Program.cs`, `RecipeManager.UI/Features/Account/Shared/UiAuthenticationStateProvider.cs` | Identifies the existing route, navigation, WebAssembly host and authenticated session. |
| Current API | `RecipeManager.API/Features/Ingredients` and `RecipeManager.API/Features/Validation/IngredientCategoryValidationExtensions.cs` | Verifies the six category endpoints and identifies the validator gap. |
| User clarification | “separate backend and ui validators, shared validators are obsolete, i will fix that later” | Settles the intended validator boundary; the existing contract and planning skill have not yet been updated. |

## Consumed API
All routes below are from the approved contract and are present under `RecipeManager.API/Features/Ingredients`. The UI must send the current access token and use the core API gateway, not the identity API client.

| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|
| `GET /api/ingredient-categories` | Contract; `Query/GetIngredientCategories/GetIngredientCategoriesEndpoint.cs` | Query: `name`, `status`, `page`, `pageSize`, `sortDirection`; `GetIngredientCategoriesResponse`, `IngredientCategoryItemDto`, action DTOs | U-1, U-2 |
| `POST /api/ingredient-categories` | Contract; `Command/CreateIngredientCategory/CreateIngredientCategoryEndpoint.cs` | `IngredientCategoryRequest`; created item | Create row; blocked |
| `PUT /api/ingredient-categories/{categoryId}` | Contract; `Command/RenameIngredientCategory/RenameIngredientCategoryEndpoint.cs` | `IngredientCategoryRequest`; no response body | Rename row; blocked |
| `DELETE /api/ingredient-categories/{categoryId}` | Contract; `Command/SoftDeleteIngredientCategory/SoftDeleteIngredientCategoryEndpoint.cs` | Route ID; no response body | U-3 |
| `POST /api/ingredient-categories/{categoryId}/restore` | Contract; `Command/RestoreIngredientCategory/RestoreIngredientCategoryEndpoint.cs` | Route ID; restored item | U-3 |
| `DELETE /api/ingredient-categories/{categoryId}/permanent` | Contract; `Command/HardDeleteIngredientCategory/HardDeleteIngredientCategoryEndpoint.cs` | Route ID; no response body | U-3 |

The deployed wire shapes of create and restore are the same item fields described by the contract, though their API-side response type names differ.

## Backend gaps
- The contract requires a UI-consumable `IngredientCategoryRequestValidator` in Shared Contracts. It is absent; the existing name validator is API-internal. The user clarified that shared validators are obsolete and will fix the outdated guidance later. Create/rename validation and dependent inline Save work remain unplanned until the contract and planning guidance reflect that decision.
- The category list endpoint exists, but no global/private ingredient classification assignment endpoint was found under `RecipeManager.API/Features/Ingredients`. Existing domain assignment guards alone do not provide a UI API for selecting or inspecting assignments. AC-48 and the ingredient-assignment portions of AC-49/AC-50 cannot be planned end to end; use `backend-planning` or `contract-design` for the relevant ingredient workflows.

## Scope
Reuse `/admin/ingredient-categories` and its existing navigation entry. The category page hosts a list workflow in the existing Blazor WebAssembly app. Authenticated non-admin users may read the catalog per contract; use returned action flags to hide unavailable mutations, while the API enforces authorization. This slice does not use or change shopping-list categories. Ingredient assignment screens and inline create/rename are blocked as noted above.

## File structure
```text
RecipeManager.UI/
├── Program.cs [modify] — register a core API client without changing the identity client.
├── Features/Ingredients/Categories/IngredientCategoriesPage.razor [modify] — retain route; host the catalog view and localized page title.
├── Features/Ingredients/Categories/IngredientCategoriesView.razor [create] — own list, filter, paging, lifecycle actions and UI state.
├── Features/Ingredients/Categories/IngredientCategoriesApiClient.cs [create] — authenticated list and lifecycle HTTP operations, wire DTOs and problem handling.
└── Resources/Features/Ingredients/Categories/IngredientCategoriesView.resx [create] — localizable catalog text, statuses and safe errors.
```

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Register the core API client using the Aspire gateway and current bearer token per request. Implement list, soft-delete, restore and permanent-delete transport; interpret 401/403/404, `ValidationProblem` and network failures without exposing diagnostics. Keep DTOs in the client boundary. Do not send tokens to the identity client or unrelated hosts. | `RecipeManager.UI/Program.cs`; `RecipeManager.UI/Features/Ingredients/Categories/IngredientCategoriesApiClient.cs` | - | AC-50, AC-51, AC-53 (catalog portions) |
| U-2 | Replace the placeholder with a localized catalog workflow. Load the API list with status All/Active/Inactive, name filter, name direction toggle, one-based pages, sizes 5/10/20 and Previous/Next; reset page on filter or page-size changes. Render Active/Inactive with inactive marked deprecated; honor returned action flags for admin and non-admin users. Provide loading, empty and load-error states and responsive desktop/phone layouts. | `RecipeManager.UI/Features/Ingredients/Categories/IngredientCategoriesPage.razor`; `RecipeManager.UI/Features/Ingredients/Categories/IngredientCategoriesView.razor`; `RecipeManager.UI/Resources/Features/Ingredients/Categories/IngredientCategoriesView.resx` | U-1 | AC-50, AC-51, AC-53 (catalog portions) |
| U-3 | Add flag-gated soft-delete, restore and permanent-delete actions. Refresh the list and action flags after success, including when a last row disappears from a page; keep loaded rows on failure. Show localized authorization, stale-state, assigned-category and unexpected-error feedback; prevent duplicate submissions and reset submitting state on every outcome. The API remains authoritative for lifecycle and assignments. | `RecipeManager.UI/Features/Ingredients/Categories/IngredientCategoriesView.razor`; `RecipeManager.UI/Resources/Features/Ingredients/Categories/IngredientCategoriesView.resx` | U-1, U-2 | AC-50, AC-51 (catalog portions) |

AC-48 and AC-49 have no implementable UI task. AC-50 is only partly covered: assignment retention and prevention of new inactive assignments require ingredient workflows. AC-52 and AC-54 are uncovered while create/rename validation is blocked.

## Test plan
No existing UI/component test harness was found. Use manual browser verification; do not assume an automated UI test project.

| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser verification | Authenticated admin and regular user see only permitted actions; direct unauthorized writes are rejected by the API. Check signed-out, expired-token, loading, empty, network and load-error states. | AC-51 | U-1, U-2, U-3 |
| Manual browser verification | All/Active/Inactive and name filters, both name sort directions, page sizes 5/10/20, Previous/Next, page reset and empty results; repeat on desktop and phone. | AC-53 | U-2 |
| Manual browser verification | Soft-delete shows deprecated state; restore returns active; permanent delete is available only for inactive, unassigned categories. Check API rejection for stale state or assignments, retained rows on failure, refresh after success and no duplicate submission. | AC-50 (catalog portion), AC-51 | U-3 |
| Deferred manual browser verification | Create and classify separately from shopping-list categories; rename while preserving global/private assignments; soft-delete, display existing deprecated assignments, reject new assignment, restore and enforce permanent-delete restrictions. | AC-48, AC-49, AC-50 | Blocked: ingredient assignment API and UI |
| Deferred manual browser verification | Inline create/rename Save and Cancel; required, over-100-character and case-insensitive duplicate name errors, including server-side validation failures and preserved input. | AC-52, AC-54 | Blocked: validator boundary |

## Risks and open questions
- The user confirmed separate UI and backend validators and will fix the obsolete shared-validator guidance later. The approved contract and UI-planning skill still require shared validation. Update the stale sources before planning inline validation; do not add the backend shared project to the UI.
- Which ingredient workflows will expose category assignment and existing assignments? The current global ingredient page is a placeholder, and the target story does not specify those routes or screens.
- AC-48, AC-49, AC-52 and AC-54 are not covered by implementable tasks or executable test rows; AC-50 has only partial catalog coverage. Do not approve this plan until the gaps and questions are resolved.
