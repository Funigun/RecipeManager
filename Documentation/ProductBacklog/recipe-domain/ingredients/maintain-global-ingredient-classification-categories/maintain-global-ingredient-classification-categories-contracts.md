---
status: approved
story: Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-us.md
---
# Contract: Maintain global ingredient classification categories

## Sources
| Item | Origin | Why needed now |
|---|---|---|
| Target Story | `Documentation/ProductBacklog/recipe-domain/ingredients/maintain-global-ingredient-classification-categories/maintain-global-ingredient-classification-categories-us.md` | Defines global admin-maintained CRUD, inline editing, filtering, name sorting, pagination, validation, and blocked deletion. |
| Ingredient classification separation | `Documentation/ProductBacklog/recipe-domain/ingredients/keep-ingredient-classification-separate/keep-ingredient-classification-separate-us.md` — AC-28: classification categories and shopping-list categories remain separate and neither substitutes for the other. | Cross-story source prevents this catalog contract from returning or mutating shopping-list categories. |
| Ingredient PRD | `Documentation/ProductBacklog/recipe-domain/ingredients/prd.md` — R-33 and AC-48 through AC-54 | Confirms the category ownership, constraints, and administrator UI behavior. |
| Ingredient domain | `Documentation/MVP/Domain.md` — Ingredient Classification Category | Defines the `Id` and required, 100-character category `Name`, plus global/private ingredient many-to-many classification. |
| Existing category model | `RecipeManager.API/Domain/Ingredients/IngredientCategory.cs` and `IngredientCategoryDomainValidator.cs` | Reuses the current strongly typed category identity and 100-character domain rule. |
| Existing action DTO pattern | `RecipeManager.API/Features/Units/ActionDtos.cs` | Reuses `CollectionActionDto.CanAdd` and extends the item-action pattern with restore/hard-delete flags. These flags guide UI visibility; backend authorization still applies. |
| Existing endpoint conventions | `RecipeManager.API/Features/Units` | Reuses authenticated Minimal API routes, `401/403/404`, `ValidationProblem` responses, 201 for create, and 204 for update/delete. |
| Existing error mapping | `RecipeManager.API/Presentation/EndpointResultExtensions.cs` | Defines the repository's ProblemDetails and validation-problem shapes. |
| Soft/hard lifecycle decision | User request while drafting this contract | Adds category soft-delete, hard-delete, and restore behavior; an inactive category keeps existing assignments but cannot be used for new assignments. |

## Endpoints
| Name | Method + route | Auth policy | Request | Response | Status codes | New/Existing |
|---|---|---|---|---|---|---|
| List ingredient classification categories | `GET /api/ingredient-categories?name={name}&status={status}&page={page}&pageSize={pageSize}&sortDirection={sortDirection}` | `RecipeManagerPolicy` | Query: optional `name`; required `status` of `all`, `active`, or `inactive`; required `page`; required `pageSize` of 5, 10, or 20; required `sortDirection` of `asc` or `desc` | `GetIngredientCategoriesResponse` | 200, 400, 401 | New |
| Create ingredient classification category | `POST /api/ingredient-categories` | `RecipeManagerPolicy` plus admin-only handler policy | `IngredientCategoryRequest` JSON body | `IngredientCategoryItemDto` | 201, 400, 401, 403 | New |
| Rename ingredient classification category | `PUT /api/ingredient-categories/{categoryId}` | `RecipeManagerPolicy` plus admin-only handler policy | `categoryId` route GUID and `IngredientCategoryRequest` JSON body | No body | 204, 400, 401, 403, 404 | New |
| Soft-delete ingredient classification category | `DELETE /api/ingredient-categories/{categoryId}` | `RecipeManagerPolicy` plus admin-only handler policy | `categoryId` route GUID | No body | 204, 400, 401, 403, 404 | New |
| Hard-delete ingredient classification category | `DELETE /api/ingredient-categories/{categoryId}/permanent` | `RecipeManagerPolicy` plus admin-only handler policy | `categoryId` route GUID | No body | 204, 400, 401, 403, 404 | New |
| Restore ingredient classification category | `POST /api/ingredient-categories/{categoryId}/restore` | `RecipeManagerPolicy` plus admin-only handler policy | `categoryId` route GUID | `IngredientCategoryItemDto` | 200, 400, 401, 403, 404 | New |

All routes belong to the Ingredients feature context. They expose only ingredient classification categories and must not reuse or expose shopping-list category rows.

Soft-delete marks a category inactive. Existing global/private ingredient assignments remain attached and readable. An inactive category is shown as deprecated but is not available for new ingredient assignments. Hard-delete is allowed only after soft-delete and only when no global or private ingredient references the category. Restore changes an inactive category back to active.

## DTOs

### `IngredientCategoryRequest`

| Field | Type | Nullability | Validation |
|---|---|---|---|
| `name` | string | Non-null | Required after trimming; maximum 100 characters; case-insensitively unique within the classification catalog, excluding the current category on rename. |

The server trims leading and trailing whitespace before uniqueness evaluation and persistence. A successful create or rename returns/persists the trimmed value.

### `IngredientCategoryItemDto`

| Field | Type | Nullability | Meaning |
|---|---|---|---|
| `categoryId` | GUID | Non-null | Stable classification-category identity. |
| `name` | string | Non-null | Persisted category display name. |
| `status` | string | Non-null | `Active` or `Inactive`. |
| `actions` | `IngredientCategoryItemActionDto` | Non-null | Action availability for the current authenticated user. |

### `GetIngredientCategoriesResponse`

| Field | Type | Nullability | Meaning |
|---|---|---|---|
| `actions` | `CollectionActionDto` | Non-null | Collection-level create availability. |
| `categories` | `IngredientCategoryItemDto[]` | Non-null; may be empty | Categories on the requested page. |
| `page` | integer | Non-null | Requested/current one-based page. |
| `pageSize` | integer | Non-null | Requested page size: 5, 10, or 20. |
| `totalCount` | integer | Non-null | Number of categories matching the name filter before paging. |
| `totalPages` | integer | Non-null | Computed page count; zero when `totalCount` is zero. |

The `name` filter uses case-insensitive contains matching. The `status` filter returns active categories, inactive categories, or both. Authenticated regular users can receive inactive rows so their deprecation state remains visible; all write actions remain unavailable to them. Results sort by `name` only, in the requested direction. Paging happens after filtering and sorting.

## Validators (Shared Contracts)

Add a shared `IngredientCategoryRequestValidator` in `RecipeManager.Api.Shared` and consume it from both backend and UI.

| Rule | Validation message |
|---|---|
| `name` is null, empty, or whitespace | `Enter a category name.` |
| Trimmed `name` is longer than 100 characters | `Category name must not exceed 100 characters.` |
| A different category has the same trimmed name using case-insensitive comparison | `A category with this name already exists.` |

Required and maximum-length rules belong in the shared validator. Case-insensitive uniqueness is a catalog rule checked by the create/rename handler after the required/length validation; it is returned through the same field-level `ValidationProblem`.

## Action DTOs

### `CollectionActionDto`

Returned by `GET /api/ingredient-categories`.

| Field | Condition true |
|---|---|
| `canAdd` | Current user has the administrator role. |

### `IngredientCategoryItemActionDto`

Returned for every list item and for successful create/restore responses.

| Field | Condition true |
|---|---|
| `canView` | Current user is authenticated. |
| `canEdit` | Current user has the administrator role. |
| `canDelete` | Category is active and current user has the administrator role. This starts soft-delete; existing assignments do not block it. |
| `canRestore` | Category is inactive and current user has the administrator role. |
| `canHardDelete` | Category is inactive, has no global/private ingredient assignments, and current user has the administrator role. |

Action flags guide the UI but do not replace server-side authorization.

## Error cases

### Authentication and authorization

| Case | Status | Shape |
|---|---|---|
| No valid authenticated user | 401 | Standard framework ProblemDetails. |
| Non-admin creates, renames, soft-deletes, hard-deletes, or restores | 403 | ProblemDetails with `detail`: `You are not authorized to perform this action.` |

Non-admin authenticated users may list the catalog and see `Active`/`Inactive` status, but receive `canAdd: false`, `canEdit: false`, `canDelete: false`, `canRestore: false`, and `canHardDelete: false`.

### Validation

Create and rename name errors return 400 `application/problem+json` using `ValidationProblem`:

```json
{
  "title": "Validation failed",
  "status": 400,
  "errors": {
    "Name": [
      "Enter a category name."
    ]
  }
}
```

The same shape is used for maximum-length and case-insensitive duplicate-name failures. The `Name` key uses the request field name in the API's PascalCase form.

Invalid list query values return 400 `ValidationProblem`. The `status`, `page`, `pageSize`, or `sortDirection` key identifies the invalid query parameter.

Soft-deleting an already inactive category, restoring an active category, or hard-deleting an active category returns 400 `ValidationProblem`:

```json
{
  "title": "Validation failed",
  "status": 400,
  "errors": {
    "CategoryId": [
      "The category is not in the required state for this operation."
    ]
  }
}
```

Hard-deleting an inactive category assigned to any global or private ingredient returns:

```json
{
  "title": "Validation failed",
  "status": 400,
  "errors": {
    "CategoryId": [
      "This category is assigned to ingredients and cannot be permanently deleted."
    ]
  }
}
```

The server checks all global and private ingredient assignments before hard-delete and must not cascade-delete those assignments.

### Missing resource

Rename, soft-delete, hard-delete, or restore of an unknown `categoryId` returns 404 ProblemDetails with `detail`: `The requested resource was not found.`

Create returns `201 Created` with the created active item and a `Location` header pointing to `/api/ingredient-categories/{categoryId}`. Restore returns `200 OK` with the restored active item. No dedicated get-by-id endpoint is required for this Story because the UI manages inline rows from the paged list.

## Open questions
- None.
