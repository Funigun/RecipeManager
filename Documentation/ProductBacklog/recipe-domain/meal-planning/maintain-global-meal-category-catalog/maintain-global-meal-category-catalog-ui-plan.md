---
status: approved
story: Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-contracts.md]
---
# UI plan: Maintain the global meal-category catalog

## Sources

| Item | Origin | Why needed now |
|---|---|---|
| Target Story: AC-23, AC-56–AC-58, AC-60–AC-62; ownership and lifecycle behavior | `Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-us.md` | Defines the admin workflow and its acceptance criteria. |
| Approved contract: five admin endpoints, active dropdown, DTOs, action flags, validation and error shapes; no rename | `Documentation/ProductBacklog/recipe-domain/meal-planning/maintain-global-meal-category-catalog/maintain-global-meal-category-catalog-contracts.md` | Defines the API boundary and available actions. |
| Admin catalog state and interaction examples | `Documentation/ProductBacklog/recipe-domain/meal-planning/Prototypes/admin-meal-categories/index.html` | Informs the list-and-dialog layout, loading, empty and error states; prototype-only state controls are not application features. |
| Existing page, admin navigation and authentication state | `RecipeManager.UI/Features/MealPlanner/Categories/MealCategoriesPage.razor`, `RecipeManager.UI/Layout/MainLayout.razor`, `RecipeManager.UI/Features/Account/Shared/UiAuthenticationStateProvider.cs` | Reuse the route, sidebar, admin role and access token. |
| WASM hosting, API gateway and localization | `RecipeManager.UI/Program.cs`, `RecipeManager.AppHost/Program.cs`, `RecipeManager.UI/Resources/Features/Account/Shared/AuthenticationDialog.resx` | Establishes client registration, Aspire gateway and resource conventions. |
| UI architecture and test infrastructure | `.github/instructions/blazor.instructions.md`, `RecipeManager.UI/RecipeManager.UI.csproj`, `RecipeManager.Tests/RecipeManager.Integration.Tests.csproj` | Sets slice boundaries; there is no existing UI/component test harness. |
| No-rename reconciliation | User approval of this UI plan | Confirms the current Story and prototype satisfy the contract's no-rename prerequisite. |

## Consumed API

Origin for all routes and DTOs is the approved `maintain-global-meal-category-catalog-contracts.md`; implementations are under `RecipeManager.API/Features/MealCategories`.

| Endpoint (method + route) | Origin | DTOs | Used by |
|---|---|---|---|
| GET `/api/meal-categories?name={name}&sortDirection={asc\|desc}` | Contract; `Query/GetMealCategories` | `GetMealCategoriesCollectionResponse`, `MealCategoryDto`, action DTOs | Admin list, filter and sort |
| POST `/api/meal-categories` | Contract; `Command/CreateMealCategory` | `CreateMealCategoryRequest`, `MealCategoryDto`; `ValidationProblem` | Add category |
| POST `/api/meal-categories/{mealCategoryId}/soft-delete` | Contract; `Command/SoftDeleteMealCategory` | `MealCategoryDto`; `ProblemDetails` | Soft delete |
| POST `/api/meal-categories/{mealCategoryId}/restore` | Contract; `Command/RestoreMealCategory` | `MealCategoryDto`; `ProblemDetails` | Restore |
| DELETE `/api/meal-categories/{mealCategoryId}` | Contract; `Command/HardDeleteMealCategory` | No success body; `ProblemDetails` | Confirm hard delete |

The authenticated GET `/api/meal-categories/dropdown` returns `MealCategoryOptionDto[]` with active entries only. It is checked for cross-layer acceptance, not consumed by this admin screen; the meal-planning selection UI is outside this Story.

## Backend gaps

- None identified against the approved contract. The five admin operations and active dropdown are present in `RecipeManager.API/Features/MealCategories`.

## Scope

Replace the existing `/admin/meal-categories` placeholder with one responsive admin catalog workflow: unpaged list, name filter and sort, inline add, soft-delete, restore and hard-delete confirmation. Keep the existing Blazor WebAssembly hosting and sidebar. The page handles route and admin access; the view owns requests, state and interactions. No rename, meal-planning screen or backend changes are planned.

## File structure

```text
RecipeManager.UI/
├── Program.cs [modify] — register the meal-planner resource client without changing the identity client.
├── Layout/MainLayout.razor [modify] — use the existing shared route constant for the meal-category sidebar link.
├── Shared/Navigation/UiRoutes.cs [modify] — define the existing admin catalog route once for navigation.
├── Features/MealPlanner/DependencyInjection.cs [create] — register the catalog client and core API gateway address.
├── Features/MealPlanner/Categories/MealCategoriesPage.razor [modify] — retain route, enforce admin access, localize title and render the view.
├── Features/MealPlanner/Categories/MealCategoriesView.razor [create] — own list, add and lifecycle workflows and their state.
├── Features/MealPlanner/Categories/Components/MealCategoryActionDialog.razor [create] — present confirmation and action errors via parameters and callbacks.
├── Features/MealPlanner/Categories/Shared/MealCategoriesApiClient.cs [create] — authenticated catalog transport, contract DTOs and response/error interpretation.
└── Resources/Features/MealPlanner/Categories/MealCategoriesView.resx [create] — localized page, catalog, action, validation and error text.
```

## Tasks

| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Register a resource-scoped core API client using the Aspire gateway and the current bearer token per request. Encode query values; implement the five contract operations and distinguish 400 field errors, 401/403, 404, 409 and transport failures without exposing diagnostics. Keep identity HTTP registration unchanged. | `RecipeManager.UI/Program.cs`; `RecipeManager.UI/Features/MealPlanner/DependencyInjection.cs`; `RecipeManager.UI/Features/MealPlanner/Categories/Shared/MealCategoriesApiClient.cs` | - | AC-23, AC-56, AC-57, AC-58, AC-60, AC-61, AC-62 |
| U-2 | Retain the existing route and sidebar link, centralize its navigation constant, and gate the page for Admin using the current authentication state. Do not fetch or expose catalog actions to regular or anonymous users. Localize the page title and access state. | `RecipeManager.UI/Features/MealPlanner/Categories/MealCategoriesPage.razor`; `RecipeManager.UI/Shared/Navigation/UiRoutes.cs`; `RecipeManager.UI/Layout/MainLayout.razor`; `RecipeManager.UI/Resources/Features/MealPlanner/Categories/MealCategoriesView.resx` | U-1 | AC-23, R-25 |
| U-3 | Build the view with initial A–Z unpaged loading, name filter, A–Z/Z–A toggle, status display and server-provided action flags. Handle loading, empty catalog, no matches, retryable load errors and responsive phone/desktop presentation. Preserve the active filter and sort on reload. | `RecipeManager.UI/Features/MealPlanner/Categories/MealCategoriesView.razor`; `RecipeManager.UI/Resources/Features/MealPlanner/Categories/MealCategoriesView.resx` | U-1, U-2 | AC-58, AC-60, R-53 |
| U-4 | Add the inline create workflow gated by `CanAdd`. Submit the entered name to the API and map `errors.Name` to localized field validation; the backend trims and validates required, length and cross-status uniqueness. Keep input and list on failure, reset submitting state in all outcomes, and refresh the current list on success. Do not duplicate validation rules: no shared meal-category UI validator exists. | `RecipeManager.UI/Features/MealPlanner/Categories/MealCategoriesView.razor`; `RecipeManager.UI/Resources/Features/MealPlanner/Categories/MealCategoriesView.resx` | U-3 | AC-23, AC-62, R-54 |
| U-5 | Add status-aware soft-delete and restore actions and confirmed hard delete. Respect `CanSoftDelete`, `CanRestore`, `CanHardDelete` and `IsInUse`; explain unavailable hard delete for in-use items and handle a 409 caused by stale state with an in-use message. Keep action failures distinct from load errors, reset busy state, and refresh after success or a stale-state conflict. The dialog only presents supplied state and callbacks. | `RecipeManager.UI/Features/MealPlanner/Categories/MealCategoriesView.razor`; `RecipeManager.UI/Features/MealPlanner/Categories/Components/MealCategoryActionDialog.razor`; `RecipeManager.UI/Resources/Features/MealPlanner/Categories/MealCategoriesView.resx` | U-3 | AC-23, AC-56, AC-57, AC-60, AC-61, R-53 |
| U-6 | Perform the manual browser and cross-layer checks below with admin and regular-user accounts and suitable referenced/unreferenced categories. | `RecipeManager.UI/Features/MealPlanner/Categories/MealCategoriesPage.razor`; `RecipeManager.UI/Features/MealPlanner/Categories/MealCategoriesView.razor`; `RecipeManager.UI/Features/MealPlanner/Categories/Components/MealCategoryActionDialog.razor`; `RecipeManager.UI/Features/MealPlanner/Categories/Shared/MealCategoriesApiClient.cs` | U-4, U-5 | AC-23, AC-56, AC-57, AC-58, AC-60, AC-61, AC-62 |

## Test plan

No UI/component test harness exists. Use manual browser verification; cross-layer checks use the authenticated dropdown and existing meal-plan data or API/integration fixtures. Do not assume the separate meal-planning selection UI exists.

| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser + API | Admin adds a category; regular-user dropdown returns it. Regular and anonymous users cannot use the catalog page or admin endpoints; no rename or management action is exposed to them. | AC-23 | U-6 |
| Manual browser | Empty and populated lists, unpaged results, initial A–Z, name filtering, no matches, Z–A toggle, loading, load failure and retry; check phone and desktop. | AC-58 | U-6 |
| Manual browser + API | Confirm hard delete of an unreferenced item; it disappears and stays absent after reload. For a referenced item, show why hard delete is unavailable; simulate a stale enabled action and verify the 409 in-use message and unchanged category. | AC-56, AC-57 | U-6 |
| Manual browser + API | Soft-delete a referenced category; the list marks it deleted, the existing meal-plan reference remains, and the regular-user dropdown excludes it. Restore it and verify the dropdown includes it again. | AC-60, AC-61 | U-6 |
| Manual browser | Submit whitespace, over-100-character and case-insensitive duplicate names, including a soft-deleted duplicate; show field errors and preserve input. Submit a padded valid name and verify its trimmed display. Check submission and action failures leave the list usable and busy state resets. | AC-62 | U-6 |

All target acceptance criteria have task and test coverage; selection and retained-reference effects require the cross-layer checks noted above.

## Risks and open questions

- The gateway exposes the identity API through `_api/recipe-manager-identity-api/`; the core API is referenced as `recipe-manager-api` in the AppHost. Verify the corresponding gateway address in the running host before relying on it; do not change the identity client's base address.
- The contract allows simple UI preflight validation, but this plan deliberately uses authoritative API validation because no shared meal-category validator is available to the UI.
