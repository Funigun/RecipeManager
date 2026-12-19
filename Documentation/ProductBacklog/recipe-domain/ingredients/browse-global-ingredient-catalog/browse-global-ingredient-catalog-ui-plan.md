---
status: draft
story: Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-ui-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-contracts.md]
---
# UI plan: Browse global ingredient catalog (UI)

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Catalog columns, combined filters, filter defaults, sorting, paging, row-action availability, and the eight acceptance criteria (numbered AC-1 through AC-8 below in document order because the Story does not label them). | `Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-ui-us.md` (Behavior and Acceptance criteria) | Defines the complete UI scope and traceability. |
| Admin catalog query, request defaults, category option queries, response fields/action flags, and query error behavior. | Approved contract: `Documentation/ProductBacklog/recipe-domain/ingredients/browse-global-ingredient-catalog/browse-global-ingredient-catalog-contracts.md` (Endpoints, DTOs, Request validation, Action DTOs, Error cases) | Authoritative API shape for catalog and filter-option loading. |
| Edit is an Admin-only modal; archived ingredients cannot be edited; the modal needs current ingredient values. | `Documentation/ProductBacklog/recipe-domain/ingredients/edit-global-ingredient/edit-global-ingredient-ui-us.md` (Ownership and scope; AC-1) | Defines what the catalog's Edit action must launch and exposes the missing detail/update API contract. |
| Archive is Active-only, confirmed, and refreshes the catalog on success. | `Documentation/ProductBacklog/recipe-domain/ingredients/archive-global-ingredient/archive-global-ingredient-ui-us.md` (Lifecycle behavior; AC-1–AC-4) | Defines behavior reached from the Archive row action. |
| Delete is available for Active or Archived rows only when unreferenced; it requires confirmation and refreshes after success. | `Documentation/ProductBacklog/recipe-domain/ingredients/permanently-delete-global-ingredient/permanently-delete-global-ingredient-ui-us.md` (Ownership and scope; Lifecycle behavior; AC-1–AC-5) | Defines behavior and the recipe-reference-dependent Delete action. |
| Use an Admin-authorized routed page, a slice root for orchestration, `ApiLoadContent`, `ApiRequestExecutor`, feature-owned models, and responsive list/table presentation. | `.github/instructions/blazor.instructions.md` (Architecture; API clients and request handling; Actions, navigation, and presentation) and `RecipeManager.UI/Features/Ingredients/Categories/IngredientCategoriesPage.razor`, `IngredientCategoriesView.razor` | Matches current UI structure, load/error handling, and responsive catalog conventions. |
| Filter options come from dedicated unpaged endpoints and map into Global Ingredients-owned UI models. No UI test project or component test harness is present; existing test projects target APIs. | Approved contract (category option endpoint definitions); `RecipeManager.UI/Features/Ingredients/Shared/GlobalIngredientsApiClient.cs`, `RecipeManager.Unit.Tests/RecipeManager.Unit.Tests.csproj`, `RecipeManager.Tests/RecipeManager.Integration.Tests.csproj` | Avoid coupling the catalog slice to category-management UI models and choose a feasible verification approach without inventing a test project. |

## Consumed API
| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|
| `GET /api/global-ingredients?status={all\|active\|archived}&name={name}&shoppingListCategoryIds={guid}&classificationCategoryIds={guid}&sortBy={name\|primaryUnit\|shoppingListCategory\|status}&sortDirection={asc\|desc}&page={page}&pageSize={5\|10\|25\|50}` | Approved contract, `Endpoints` and `DTOs` | `GetGlobalIngredientCatalogResponse`, `GlobalIngredientCatalogItemDto`, `CollectionActionDto`, `GlobalIngredientCatalogItemActionDto` | Catalog client and view-model mapping; catalog root for load, filtering, sorting, and paging. |
| `GET /api/ingredient-categories/options` | Approved contract | `IngredientCategoryOptionDto[]` | Classification-category filter options; retain inactive/deprecated options. |
| `GET /api/shopping-list-categories/options/all` | Approved contract | `ShoppingListCategoryOptionDto[]` | Shopping-list-category filter options, including inactive values; leave active-only assignment options unchanged. |

## Backend gaps
- No approved or implemented global-ingredient API contract was found for Edit's current-value load and update, Archive, or permanent Delete. The browse contract supplies row action flags but no mutation routes or links; the inspected API source has no global-ingredient feature endpoints. These gaps do not block this slice: render the row actions disabled, and plan their workflows separately once the APIs are defined through `contract-design` or `backend-planning`. Do not infer routes or payloads.

## Defaults applied
- Keep the existing `/admin/ingredients` route and add the established `[Authorize(Roles = "Admin")]` page guard, following `RecipeManager.UI/Features/Units/UnitsPage.razor`.
- Use the existing filter-toolbar pattern with draft controls and an Apply action; reset to page 1 when applying filters, sorting, or changing page size. Keep applied state separate from draft state.
- Load both category option lists from the dedicated unpaged endpoints. Map their transport responses into Global Ingredients-owned models; do not use category-management UI models in this slice.
- Use `PageState`, `ApiLoadState<T>`, `ApiLoadContent`, `ApiRequestExecutor`, and a localized feature policy for request handling. Use the existing global `ConfirmationDialog` for destructive actions once their API contracts exist.
- Per the user's decision, add the Edit, Archive, and Delete row buttons now but keep them disabled; implement their workflows separately.
- Keep table and filter controls usable on phone layouts; use compact/card-style row presentation when the table cannot fit, with accessible names and tooltips for icon actions.
- Do not add a UI validator for filters: dropdowns constrain status/sort/page-size values, and the name field has no contract-defined length limit.

## Scope
Modify the existing Admin ingredients page and add its catalog slice root, feature-owned API client/contracts/policy, models, filter controls, and responsive table. The root owns loading, request state, and applied filter/sort/page state; children receive data and callbacks only. Keep the existing route and do not add a detail view. Display the Edit, Archive, and Delete buttons but keep them disabled; do not wire their workflows in this slice.

## File structure
```text
RecipeManager.UI/
└── Features/Ingredients/
    ├── DependencyInjection.cs [modify] — Register the global catalog client and feature API policy.
    ├── GlobalIngredientsPage.razor [modify] — Add Admin authorization and localized page title while retaining the existing route.
    ├── GlobalIngredientsView.razor [create] — Own catalog/filter-option loading, request/error state, and applied filter/sort/page workflow.
    ├── GlobalIngredientsView.razor.css [create] — Provide narrow-screen catalog layout and touch-friendly action presentation.
    ├── GlobalIngredientsView.resx [create] — Localize page, filter, column, status, action, loading, empty, retry, and error text.
    ├── Components/
    │   ├── GlobalIngredientCatalogFilters.razor [create] — Render name, status, shopping-list category, and multi-select classification filters with Apply/Reset callbacks.
    │   └── GlobalIngredientCatalogTable.razor [create] — Render the required columns, sortable headers, row action affordances, and paging controls.
    ├── Models/
    │   ├── GlobalIngredientCatalogFilterModel.cs [create] — Keep draft/applied filter and sort values feature-specific.
    │   ├── GlobalIngredientCatalogItemViewModel.cs [create] — Map catalog rows and action flags from transport DTOs.
    │   ├── GlobalIngredientFilterCategoryOptionViewModel.cs [create] — Represent category options owned by this catalog slice.
    │   ├── GlobalIngredientFilterOptionsViewModel.cs [create] — Combine the two category option lists for the filter controls.
    │   └── GlobalIngredientCatalogViewModel.cs [create] — Map catalog items, collection actions, and response paging metadata.
    └── Shared/
        ├── GlobalIngredientsApiClient.cs [create] — Execute the catalog GET and map transport results to UI view models.
        ├── GlobalIngredientsApiContracts.cs [create] — Define catalog and filter-option response DTOs from the approved contract.
        └── GlobalIngredientCatalogApiPolicies.cs [create] — Define localized load/error handling for catalog reads.
```

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Add catalog and filter-option response contracts, client, mappings into slice-owned models, DI registration, and localized load policy. Use the approved catalog endpoint and dedicated unpaged option endpoints. | `Shared/GlobalIngredientsApiContracts.cs`, `Shared/GlobalIngredientsApiClient.cs`, `Shared/GlobalIngredientCatalogApiPolicies.cs`, `Models/GlobalIngredientCatalogItemViewModel.cs`, `Models/GlobalIngredientCatalogViewModel.cs`, `Models/GlobalIngredientFilterOptionsViewModel.cs`, `DependencyInjection.cs` | - | AC-1, AC-2, AC-3, AC-4, AC-5, AC-7 |
| U-2 | Add feature-specific draft/applied filter state and focused controls. Support combined filters, repeated IDs for both multi-select category filters, the three status choices with Active default, and deprecated classification options. | `Models/GlobalIngredientCatalogFilterModel.cs`, `Components/GlobalIngredientCatalogFilters.razor`, `GlobalIngredientsView.resx` | U-1 | AC-2, AC-3 |
| U-3 | Build the Admin page and slice root plus responsive table. Load catalog/options through `ApiRequestExecutor` and `ApiLoadContent`; cover loading, retry/error, empty, sorting, paging, columns, and display action availability from API flags. | `GlobalIngredientsPage.razor`, `GlobalIngredientsView.razor`, `GlobalIngredientsView.razor.css`, `Components/GlobalIngredientCatalogTable.razor`, `GlobalIngredientsView.resx` | U-1, U-2 | AC-1, AC-4, AC-5, AC-6, AC-7 |
| U-4 | Add the Edit, Archive, and Delete row buttons, keeping them disabled and without click handlers. Use the response action flags to preserve row availability rules; defer workflows to separate work after their APIs are contracted. | `GlobalIngredientsView.razor`, `Components/GlobalIngredientCatalogTable.razor` | U-3 | AC-6, AC-7, AC-8 (buttons only; workflows deferred) |

## Test plan
| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser | As Admin, open `/admin/ingredients`; verify the required columns, default Active filter, loading/retry/error and empty states, and that non-Admins cannot access the page. | AC-1, AC-3 | U-3 |
| Manual browser | Combine name, status, shopping-list category, and classification filters; select multiple values in either category control; verify matching uses any selected category value, filters combine, and inactive classification options remain selectable. | AC-2, AC-3 | U-2, U-3 |
| Manual browser | Sort each supported column in both directions; verify Name ascending initially and Active before Archived for Status ascending. | AC-4 | U-3 |
| Manual browser | Change among page sizes 5, 10, 25, and 50; verify 10 initially and Previous/Next navigation, including first/last-page disabled states. | AC-5 | U-3 |
| Manual browser | Verify row action visibility follows the API action flags (for example, Archived rows omit Edit and Archive), recipe-referenced rows have Delete disabled, and every rendered action button remains disabled in this slice. | AC-6, AC-7 | U-3, U-4 |
| Manual browser | Verify Edit, Archive, and Delete buttons are present where the API action flags allow them, remain disabled, and invoke no action workflow. | AC-8 (buttons only; workflows deferred) | U-4 |

## Risks and open questions
- Edit, Archive, and Delete workflows are intentionally deferred to separate work; their backend contract gaps are nonblocking for this slice because the buttons remain disabled. No other blocking UI questions remain.
