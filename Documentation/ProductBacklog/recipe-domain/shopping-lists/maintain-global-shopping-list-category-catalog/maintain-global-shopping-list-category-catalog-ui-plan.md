---
status: draft
story: Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-contracts.md]
---
# UI plan: Maintain the global shopping-list category catalog

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Ownership, lifecycle, UI behavior and AC-23, AC-60–AC-67 | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-us.md` | Defines this slice and its acceptance criteria. |
| Approved routes, action flags, ordering and error shapes; separate UI and backend validation | `Documentation/ProductBacklog/recipe-domain/shopping-lists/maintain-global-shopping-list-category-catalog/maintain-global-shopping-list-category-catalog-contracts.md` | Defines the API and validation ownership. |
| UI and backend validators must be separate; no shared code between UI and backend | User clarification during UI planning | Resolves validation ownership without a shared validators project. |
| Page/slice separation, API boundaries, localization and responsive behavior | `.github/instructions/blazor.instructions.md` | Defines the UI architecture. |
| Existing placeholder and admin navigation; WebAssembly gateway and in-memory bearer token | `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesPage.razor`, `RecipeManager.UI/Layout/MainLayout.razor`, `RecipeManager.UI/Features/Account/Shared/UiAuthenticationStateProvider.cs`, `RecipeManager.AppHost/Program.cs` | Reuse the route and shell, and connect the client to the core API. |
| API implementation and catalog integration tests | `RecipeManager.API/Features/ShoppingListCategories`, `RecipeManager.Tests/CoreApi/ShoppingListCategories/ShoppingListCategoriesTests.cs` | Check the implemented transport shapes and existing backend coverage. |
| Existing MudBlazor dialog provider and localization resources; no UI/component test harness | `RecipeManager.UI/Layout/MainLayout.razor`, `RecipeManager.UI/Features/Account/Shared/AuthenticationDialog.razor`, `RecipeManager.UI/Resources`, `RecipeManager.Unit.Tests/RecipeManager.Unit.Tests.csproj`, `RecipeManager.Tests/RecipeManager.Integration.Tests.csproj` | Reuse the dialog infrastructure; use browser checks for UI behavior. |

## Consumed API

Routes below are relative to the core API; the WebAssembly client uses the Aspire gateway. The approved contract is the source of the wire format; the code paths show its current implementation. API types belong to the backend; the UI defines its own transport and presentation types.

| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|
| GET `/api/shopping-list-categories?status={status}` | Approved contract; `RecipeManager.API/Features/ShoppingListCategories/Query/GetShoppingListCategories` | `GetShoppingListCategoriesResponse`: status, collection actions, ordered categories and item actions | Admin list, filter and refresh |
| POST `/api/shopping-list-categories` | Approved contract; `RecipeManager.API/Features/ShoppingListCategories/Command/CreateShoppingListCategory` | `CreateShoppingListCategoryRequest` (`Name`); category-shaped `CreateShoppingListCategoryResponse` | Create |
| PUT `/api/shopping-list-categories/order` | Approved contract; `RecipeManager.API/Features/ShoppingListCategories/Command/ReorderShoppingListCategories` | `ReorderShoppingListCategoriesRequest` (`CategoryId`, `TargetPosition`); ordered category-shaped response list | Reorder |
| DELETE `/api/shopping-list-categories/{categoryId}` | Approved contract; `RecipeManager.API/Features/ShoppingListCategories/Command/SoftDeleteShoppingListCategory` | No response body | Confirm and soft-delete |
| POST `/api/shopping-list-categories/{categoryId}/restore` | Approved contract; `RecipeManager.API/Features/ShoppingListCategories/Command/RestoreShoppingListCategory` | No response body | Restore |
| DELETE `/api/shopping-list-categories/{categoryId}/permanent` | Approved contract; `RecipeManager.API/Features/ShoppingListCategories/Command/PermanentlyDeleteShoppingListCategory` | No response body | Confirm and permanently delete |

`GET /api/shopping-list-categories/options` exists for authenticated users and returns active options in position order. It is not consumed by the admin page; use it for cross-feature checks, not as a substitute for the admin catalog.

## Backend gaps
- Ingredient assignment APIs are not present in `RecipeManager.API/Features`; the active-options endpoint alone cannot prove that a new assignment to an inactive category is rejected. This blocks the assignment portion of AC-62 and its end-to-end UI check.
- Shopping-list generation APIs are not present there. They block the generated-list portion of AC-63 and its end-to-end UI check. Existing ingredient assignments and restore behavior also cannot be verified through an ingredient UI/API yet.
- These gaps do not block the catalog screen's six endpoints. Use `backend-planning` or `contract-design` for the missing dependent workflows; do not invent routes.

## Scope

Keep the existing `/admin/shopping-list-categories` page and admin navigation. The page gates access using the current authentication state and renders an admin catalog workflow root; the API remains authoritative for authorization. Use the existing WebAssembly hosting and MudBlazor providers. The screen supports All (initial), Active and Inactive filters, position-ordered rows, create, active-row reorder, soft-delete, restore and permanent-delete. Use a shared app-styled confirmation dialog for both deletion actions. No ingredient assignment or generated-list screen is added.

## File structure
```text
RecipeManager.UI/
├── Program.cs [modify] — register the Ingredients module and core API client
├── Features/Ingredients/DependencyInjection.cs [create] — register the catalog client with the core API gateway address
├── Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesPage.razor [modify] — preserve route, gate admin access, localize title and render workflow
├── Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.razor [create] — own catalog state, interactions, mapping and API orchestration
├── Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesApiClient.cs [create] — catalog HTTP calls, UI-owned wire models and problem decoding
├── Features/Ingredients/ShoppingList/Categories/Components/CreateShoppingListCategoryForm.razor [create] — create fields, passed validation state and callbacks
├── Features/Ingredients/ShoppingList/Categories/Models/CreateShoppingListCategoryFormModel.cs [create] — create form state
├── Features/Ingredients/ShoppingList/Categories/Models/CreateShoppingListCategoryValidator.cs [create] — UI-owned immediate name validation
├── Shared/Components/ConfirmationDialog.razor [create] — reusable styled confirm/cancel dialog with caller-supplied text
└── Resources/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.resx [create] — catalog and dialog text, validation, status and error messages
```

The page can use the view's resource type for its title. The existing sidebar already links to the route; no navigation file change is needed.

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Register a core-API client using the Aspire gateway rather than the identity client. Send the current access token on each request; keep request/response transport types UI-owned. Decode `ValidationProblem` separately from 401, 403, 404, server, transport and malformed-response failures. Do not expose server diagnostics. | `RecipeManager.UI/Program.cs`, `RecipeManager.UI/Features/Ingredients/DependencyInjection.cs`, `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesApiClient.cs` | - | AC-23, AC-60–AC-62, AC-64–AC-67 |
| U-2 | Replace the placeholder with a localized page and admin-only workflow. Respect authentication changes, never treat client gating as security, and fetch All initially. Render sorted results and filter changes with distinct loading, empty and load-error states. Preserve existing rows on failed refresh. | `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesPage.razor`, `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.razor`, `RecipeManager.UI/Resources/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.resx` | U-1 | AC-23, AC-66, AC-67 |
| U-3 | Add the create form and workflow with a UI-owned validator for required, non-whitespace name and maximum length 100. Show localized immediate field feedback. Submit valid input to the API, map `errors.Name` including duplicate-name errors to the field, retain form state on failure, and show localized success. Refresh the selected filter on success; backend validation remains authoritative. Do not share validators or code with the backend. | `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/Components/CreateShoppingListCategoryForm.razor`, `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/Models/CreateShoppingListCategoryFormModel.cs`, `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/Models/CreateShoppingListCategoryValidator.cs`, `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.razor`, `RecipeManager.UI/Resources/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.resx` | U-2 | AC-23, AC-60, AC-61, AC-67 |
| U-4 | Add keyboard-operable move controls for active rows, gated by collection and item `CanReorder`; send the selected row ID and zero-based target active position. Disable invalid boundary moves, handle stale-state validation, and refresh the selected filter after success. Never derive target positions from filtered inactive rows. | `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.razor`, `RecipeManager.UI/Resources/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.resx` | U-2 | AC-23, AC-61, AC-66, AC-67 |
| U-5 | Add one shared confirmation dialog for soft and permanent deletion. Gate actions using the returned flags; for an inactive assigned row, show a localized reason permanent deletion is unavailable. On confirmation call the matching endpoint; cancel must not mutate. Restore without a delete confirmation. Display operation errors, including stale assignment failures, and refresh the current filter after success. | `RecipeManager.UI/Shared/Components/ConfirmationDialog.razor`, `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.razor`, `RecipeManager.UI/Resources/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.resx` | U-2 | AC-61, AC-62, AC-64, AC-65, AC-66, AC-67 |
| U-6 | Finish localized success, validation and request-error states without clearing unrelated loaded data; reset submitting state in all outcomes. Make the list, form, action controls and confirmation usable at phone and desktop widths with accessible names and keyboard operation. | `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.razor`, `RecipeManager.UI/Features/Ingredients/ShoppingList/Categories/Components/CreateShoppingListCategoryForm.razor`, `RecipeManager.UI/Shared/Components/ConfirmationDialog.razor`, `RecipeManager.UI/Resources/Features/Ingredients/ShoppingList/Categories/ShoppingListCategoriesView.resx` | U-3, U-4, U-5 | AC-60–AC-62, AC-64–AC-67 |

## Test plan
| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser + API | Admin creates and moves active categories; regular user cannot use admin page or mutation endpoints; active-options endpoint reflects the new order. | AC-23, AC-61 | U-1, U-2, U-3, U-4 |
| Manual browser | Check immediate field feedback for blank and overlength names; submit case-insensitive duplicate names, including an inactive duplicate, and show the API reason by the field while retaining input. | AC-60, AC-67 | U-3, U-6 |
| Manual browser + API | Reorder at both boundaries; filter All, Active and Inactive; verify unique positions, active-first order and current-filter refresh. | AC-61, AC-66 | U-2, U-4, U-5 |
| Manual browser + API | Cancel and confirm soft-delete; verify inactive placement and exclusion from active options. Restore and verify placement at the end of active rows. Actual assignment enforcement is blocked as noted above. | AC-62, AC-64 | U-5 |
| Manual browser + API with seeded assigned rows | Check unavailable permanent deletion explains the reason for both ingredient types; remove an unassigned inactive row; exercise a stale assignment and show the API validation error. | AC-65 | U-5, U-6 |
| Manual browser | Exercise loading, empty, validation, request failure, success and retry, including failure after data is loaded. At phone and desktop widths use keyboard-only navigation, check accessible names and both confirmation outcomes. | AC-67 | U-2, U-3, U-4, U-5, U-6 |
| Blocked end-to-end | Verify existing Global and Private Ingredient assignments and generated-list grouping remain valid through soft-delete and restore; verify new assignments reject inactive categories. | AC-62, AC-63, AC-64 | Blocked by backend gaps; no dependent UI task planned |

The catalog portion of AC-23 and AC-60–AC-62, AC-64–AC-67 has tasks and checks. AC-63 has no executable UI task or end-to-end check until the missing workflows exist; the assignment portions of AC-62 and AC-64 are likewise not fully verifiable.

## Risks and open questions
- **Validation ownership:** the user confirmed separate UI and backend validators with no shared code. Immediate UI checks cover field rules; uniqueness and current state remain backend-authoritative.
- **Coverage:** the API options query proves availability/order only, not the ingredient assignment or generated-list behavior. AC-63 and the cross-feature portions of AC-62/AC-64 remain blocked.
- **Permanent-delete availability:** the action flag suppresses the command for assigned inactive rows. Show a reason based on the flag and still handle an API rejection if assignments change after loading.
- **Gateway and auth:** confirm the deployed gateway exposes the core service at the configured relative address and sends the current bearer token. Existing authentication state is in memory; expired or absent tokens must lead to a visible authorization state, not a misleading empty catalog.
