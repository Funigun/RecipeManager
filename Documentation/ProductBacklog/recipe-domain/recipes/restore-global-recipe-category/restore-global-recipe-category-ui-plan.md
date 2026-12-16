---
status: draft
story: Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-ui-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-contracts.md]
---
# UI plan: Restore a global recipe category (UI)

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Restore ownership, lifecycle, and three acceptance criteria | `Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-ui-us.md` | Defines the UI's authorized user, row action, success announcement, and failure-state behavior. |
| Approved restore endpoint and response contract | `Documentation/ProductBacklog/recipe-domain/recipes/restore-global-recipe-category/restore-global-recipe-category-contracts.md` | Defines the exact POST route, no-body request, `204` response, and catalog refresh behavior. |
| Blazor architecture and API-handling rules | `.github/instructions/blazor.instructions.md` | Guides slice ownership, request state, localization, mapping, and accessibility-conscious UI implementation. |
| Existing catalog page, view, table, models, API client, policies, and resources | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/` | Establishes the existing admin route, row presentation, catalog refresh path, request handling, and reuse boundaries. |
| Existing catalog API query and endpoint | `RecipeManager.API/Features/RecipeCategories/Query/GetRecipeCategoryCatalog/GetRecipeCategoryCatalogEndpoint.cs`, `GetRecipeCategoryCatalogQuery.cs` | Confirms the catalog response already exposes `CanRestore` for inactive categories and provides the existing refresh contract. |
| UI and test project definitions | `RecipeManager.UI/RecipeManager.UI.csproj`, `RecipeManager.Tests/RecipeManager.Integration.Tests.csproj`, `RecipeManager.Unit.Tests/RecipeManager.Unit.Tests.csproj` | Confirms there is no UI/component test project or harness; UI checks must be manual browser verification. |

## Consumed API
| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|
| `POST /api/recipe-categories/{categoryId}/restore` | Approved contract: `restore-global-recipe-category-contracts.md` | Route `Guid`; no request body or response DTO; `204 No Content` | Existing catalog view through its API client; refreshes the catalog after success. Contracted but not yet implemented in the Recipe Categories API. |
| `GET /api/recipe-categories?status=…&name=…&sortBy=name&sortDirection=…&page=…&pageSize=…` | `RecipeManager.API/Features/RecipeCategories/Query/GetRecipeCategoryCatalog/GetRecipeCategoryCatalogEndpoint.cs`; current client query builder | API `GetRecipeCategoryCatalogResponse`; UI `RecipeCategoryCatalogResponse` and `RecipeCategoryCatalogItemResponse`, including `Actions.CanRestore` | Existing catalog load and post-restore refresh. |
| `GET /api/recipe-categories/types` | Existing `RecipeCategoryCatalogApiClient.GetCatalogAsync` | API type-option response; UI `RecipeCategoryTypeOptionResponse[]` | Indirectly called by the existing catalog loader during refresh; no new type workflow is planned. |

## Backend gaps
- The approved contract specifies `POST /api/recipe-categories/{categoryId}/restore`, but the current `RecipeManager.API/Features/RecipeCategories` code has no restore endpoint or command. UI integration and its API-backed checks depend on that implementation. Do not substitute or invent another route; run backend planning if the endpoint implementation needs a plan.

## Scope
Extend the existing admin catalog at `/admin/recipe-categories`. The page remains admin-authorized; `ListRecipeCategoryCatalogView` owns restore workflow state and API calls, and the existing table presents the row action. Reuse its current filter, paging, loading, empty, and retry behavior. No new page, dialog, filter model, form validator, or shared state is needed. No other category operation is in scope.

## File structure
```text
RecipeManager.UI/
└── Features/Recipes/Categories/ListRecipeCategoryCatalog/
    ├── ListRecipeCategoryCatalogView.razor [modify] — own restore request, refresh, and accessible success/error display
    ├── ListRecipeCategoryCatalogView.resx [modify] — localized restore action, success, and failure text
    ├── Components/RecipeCategoryCatalogTable.razor [modify] — show an accessible Restore action on eligible inactive rows
    ├── Models/RecipeCategoryCatalogItemViewModel.cs [modify] — map the catalog's CanRestore capability
    ├── Shared/RecipeCategoryCatalogApiClient.cs [modify] — call the contract's no-body POST and interpret 204
    └── Shared/RecipeCategoryCatalogApiPolicies.cs [modify] — map restore failures to localized UI messages
```

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Map `Actions.CanRestore` onto the catalog item model. Add a labeled, touch-usable Restore action to the existing table only when the item is inactive and can be restored; keep the page's admin authorization. | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Models/RecipeCategoryCatalogItemViewModel.cs`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Components/RecipeCategoryCatalogTable.razor` | - | AC-1 |
| U-2 | Add a client call for the exact contract POST with no body and `204` success. In the view, own a separate restore request state, disable the action while pending, reload through the existing catalog loader after success, and announce success through a localized `role="status"` / `aria-live="polite"` message. | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Shared/RecipeCategoryCatalogApiClient.cs`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/ListRecipeCategoryCatalogView.razor`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Shared/RecipeCategoryCatalogApiPolicies.cs`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/ListRecipeCategoryCatalogView.resx` | U-1; backend restore endpoint implementation | AC-2 |
| U-3 | Map restore failures (including validation, forbidden, not-found, network, and unexpected errors) to localized messages using the operation policy and separate request state. Do not replace or optimistically alter the loaded row on failure; keep it inactive and preserve catalog filters/page. | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/ListRecipeCategoryCatalogView.razor`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Shared/RecipeCategoryCatalogApiPolicies.cs`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/ListRecipeCategoryCatalogView.resx` | U-2; backend restore endpoint implementation | AC-3 |
| U-4 | Manually verify admin access, action visibility, success refresh/announcement, failure preservation, and catalog loading, empty, retry/error, pending, and validation states in a browser. | Existing catalog page/view/table listed above | U-1, U-2, U-3; backend restore endpoint implementation | AC-1, AC-2, AC-3 |

## Test plan
| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser verification | As an admin, open the existing catalog with active and inactive categories. Confirm Restore is available only on eligible inactive rows, has an accessible name, and is usable at phone width. Confirm the page remains admin-only. | AC-1 | U-1, U-4 |
| Manual browser verification | Complete a restore with the contract's `204` response. Confirm the existing catalog loader runs, the refreshed result reflects the active category where the current filter includes it, and an accessible polite success status is announced. | AC-2 | U-2, U-4 |
| Manual browser verification | Cause the restore request to fail in a controlled test environment (including a validation failure). Confirm localized error feedback, no row mutation or catalog-state loss, and that the category remains inactive and can be retried. | AC-3 | U-3, U-4 |
| Manual browser verification | Check initial loading, an empty result, catalog-load error and retry, pending restore action, and a restore validation error. | AC-1, AC-3 | U-4 |

No UI/component test harness exists in the inspected projects, so no automated UI test is proposed.

## Risks and open questions
- The backend restore endpoint is not implemented yet; U-2 through U-4 cannot be verified against the API until it is available.
- If the catalog is filtered to `Inactive`, a successful restore makes the category no longer match the current query, so refresh may remove it from the visible rows rather than show its new `Active` status in place. The Story does not say whether to change the filter, keep the row visible, or accept its removal; resolve this before implementation of the post-restore refresh behavior.
