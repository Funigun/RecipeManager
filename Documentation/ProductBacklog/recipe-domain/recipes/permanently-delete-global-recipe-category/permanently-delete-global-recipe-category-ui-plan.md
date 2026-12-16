---
status: draft
story: Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-ui-us.md
depends_on: [Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-contracts.md]
---
# UI plan: Permanently delete a global recipe category (UI)

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Target Story | `Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-ui-us.md` — Ownership and scope, Lifecycle behavior, Acceptance criteria 1–4 | Defines who can use the action, when it is offered, the confirmation and catalog behavior, and all required outcomes. |
| Approved contract | `Documentation/ProductBacklog/recipe-domain/recipes/permanently-delete-global-recipe-category/permanently-delete-global-recipe-category-contracts.md` — Endpoints, DTOs, Error cases | Gives the exact DELETE route, empty 204 response, validation error field, failure cases, and required catalog refresh; prevents inventing API details. |
| Blazor architecture | `.github/instructions/blazor.instructions.md` — Vertical Slice Architecture, API result and error handling, Localization, Responsive UI | Guides slice-root orchestration, shared-dialog use, API request handling, localization, and accessible responsive actions. |
| Existing catalog UI | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/ListRecipeCategoryCatalogView.razor`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Components/RecipeCategoryCatalogTable.razor`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Shared/RecipeCategoryCatalogApiClient.cs`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Models/RecipeCategoryCatalogItemViewModel.cs` | Reuse the current catalog workflow, table boundary, HTTP client, and item mapping. |
| Existing API catalog response | `RecipeManager.API/Features/RecipeCategories/Query/GetRecipeCategoryCatalog/GetRecipeCategoryCatalogQuery.cs`; `RecipeManager.API/Features/RecipeCategories/RecipeCategoriesGroup.cs` | Confirms the catalog already returns `Actions.CanPermanentlyDelete` and identifies the existing catalog route used for refresh. |
| Existing shared confirmation UI | `RecipeManager.UI/Shared/Components/ConfirmationDialog.razor` | Reuse the app-styled dialog for distinct permanent-delete wording and explicit confirm/cancel choices. |
| Test infrastructure | `RecipeManager.Tests/RecipeManager.Integration.Tests.csproj`; `RecipeManager.Tests/CoreApi/RecipeCategories/RecipeCategoryCatalogTests.cs` | The discovered category tests exercise the API; no UI/component test harness was found, so UI acceptance checks are manual browser checks. |

## Consumed API
| Endpoint (method + route) | Origin (contract / OpenAPI / code path) | DTOs | Used by |
|---|---|---|---|
| `DELETE /api/recipe-categories/{categoryId}/permanent` | Approved contract, Endpoints | `categoryId` route `Guid`; no request body or response DTO; `204 No Content` on success; `400 ValidationProblem` includes `errors.CategoryId` | Catalog view's permanent-delete action through its API client; implementation is blocked by the backend gap below. |
| `GET /api/recipe-categories` | Existing code: `RecipeCategoryCatalogApiClient.GetCatalogAsync`; `GetRecipeCategoryCatalogEndpoint` | API `GetRecipeCategoryCatalogResponse` / UI `RecipeCategoryCatalogResponse`, including category action flags | Existing catalog load/refresh after a successful deletion. |
| `GET /api/recipe-categories/types` | Existing code: `RecipeCategoryCatalogApiClient.GetCatalogAsync`; `GetRecipeCategoryTypesEndpoint` | API `RecipeCategoryTypeOptionDto[]` / UI `RecipeCategoryTypeOptionResponse[]` | Existing catalog client fetches type options as part of its catalog load/refresh. No new type UI is planned. |

## Backend gaps
- The approved contract defines `DELETE /api/recipe-categories/{categoryId}/permanent`, but no matching endpoint exists under `RecipeManager.API/Features/RecipeCategories`. This blocks implementing and verifying the delete-client workflow and its success/failure outcomes. Add the contract operation through backend planning; do not change the route or infer another endpoint.

## Scope
Extend the existing admin recipe-category catalog at `/admin/recipe-categories`; do not add a page, route, or category-management workflow. Map the existing catalog permission into the item UI model and render an accessible Permanent delete action only when the server-provided `CanPermanentlyDelete` flag is true. Keep API calls, dialog result handling, request/error state, refresh, and success announcement in `ListRecipeCategoryCatalogView`. Reuse the shared app-styled confirmation dialog; the table only presents the action and reports the chosen item through a callback. Keep current loading, retry, and empty-catalog behavior. Show mutation errors separately from catalog loading, and keep the catalog unchanged on cancellation or deletion failure. Keep the existing responsive catalog presentation; add no filter or paging state.

## File structure
```text
RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/
├── ListRecipeCategoryCatalogView.razor [modify] — Own confirmation, permanent-delete request state, error handling, catalog refresh, and accessible success status.
├── ListRecipeCategoryCatalogView.resx [modify] — Add localized action, dialog, success, and failure text.
├── Components/RecipeCategoryCatalogTable.razor [modify] — Show the accessible action only for eligible rows and forward the item to the view.
├── Models/RecipeCategoryCatalogItemViewModel.cs [modify] — Map the catalog's `CanPermanentlyDelete` action flag.
└── Shared/
    ├── RecipeCategoryCatalogApiClient.cs [modify] — Add the contract-defined DELETE call and handle its empty success response.
    └── RecipeCategoryCatalogApiPolicies.cs [modify] — Localize operation-level authorization, not-found, validation, network, and unexpected failures.
```

## Tasks
| ID | Description | Files/area | Depends on | Covers (AC-/R-) |
|---|---|---|---|---|
| U-1 | Map `Actions.CanPermanentlyDelete` to the catalog item model and add a labeled, touch-accessible table action shown only when that permission is true. Do not have the table call the API. | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Models/RecipeCategoryCatalogItemViewModel.cs`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Components/RecipeCategoryCatalogTable.razor` | - | AC-1 |
| U-2 | Add a typed client call for the exact contract DELETE route and an operation policy for its result. Keep the no-body/204 contract; map `CategoryId` validation to a localized, user-safe reason rather than displaying raw server text. Blocked until the backend endpoint exists. | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Shared/RecipeCategoryCatalogApiClient.cs`; `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/Shared/RecipeCategoryCatalogApiPolicies.cs` | Backend gap | AC-3, AC-4 |
| U-3 | Add localized permanent-delete, confirmation, cancel, success-status, and failure messages, including the category-in-use/not-eligible explanation. | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/ListRecipeCategoryCatalogView.resx` | - | AC-1, AC-2, AC-3, AC-4 |
| U-4 | Orchestrate the action in the catalog view: open the shared app-styled confirmation dialog; make no request on cancel; on confirmation call the client through `ApiRequestExecutor`; keep the item on failure and show the localized reason; on success refresh the existing catalog and announce success in an accessible status region. Keep deletion request errors separate from catalog load errors. Blocked on U-2/backend implementation. | `RecipeManager.UI/Features/Recipes/Categories/ListRecipeCategoryCatalog/ListRecipeCategoryCatalogView.razor` | U-1, U-2, U-3 | AC-1, AC-2, AC-3, AC-4 |

## Test plan
| Level | What is tested | Covers | Task |
|---|---|---|---|
| Manual browser verification | As an admin, check an inactive unassigned row has a labeled Permanent delete action; open it and confirm the app-styled dialog appears. Check active and assigned rows do not offer the action. | AC-1 | U-1, U-4 |
| Manual browser verification | Open the confirmation and cancel. Check the dialog closes, the category stays in the catalog, and no DELETE request is sent. | AC-2 | U-4 |
| Manual browser verification | Confirm deletion against the implemented contract endpoint. Check the catalog refresh removes the category and a polite accessible status announcement reports success. | AC-3 | U-2, U-4 |
| Manual browser verification | Exercise an assigned-category validation response and a failed DELETE. Check the item remains, the error is localized and explains why deletion is blocked, and no raw server diagnostic is shown. | AC-4 | U-2, U-4 |
| Manual browser verification | Check initial loading, catalog load error/retry, empty catalog, and deletion validation/error states do not discard loaded catalog state. | AC-1, AC-4 | U-4 |

## Risks and open questions
- The delete workflow and its end-to-end checks remain blocked until the backend implements the approved endpoint.
- No UI/component automated test harness was found; use manual browser verification unless a UI test harness is added separately.
- No unresolved contract or Story details remain. The `CategoryId` validation text has no stable error code, so show the localized general explanation that the category is no longer eligible (for example, it is assigned or active), not server text.
