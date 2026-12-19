using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.ShoppingList.Categories.Shared;

public sealed class ShoppingListCategoryApiPolicies(
    IStringLocalizer<ShoppingListCategoriesResources> localizer)
{
    public ApiOperationPolicy Load { get; } =
        CreatePolicy(localizer, ApiFailureDisplay.Inline, "CatalogLoadValidationError");

    public ApiOperationPolicy Create { get; } =
        CreatePolicy(localizer, ApiFailureDisplay.Snackbar, "CatalogChangedError")
            .MapValidationFor(nameof(CreateShoppingListCategoryFormModel.Name))
            .WithSuccessMessage(localizer["CreateSuccess"]);

    public ApiOperationPolicy Reorder { get; } =
        CreatePolicy(localizer, ApiFailureDisplay.Snackbar, "CatalogChangedError")
            .WithSuccessMessage(localizer["ReorderSuccess"]);

    public ApiOperationPolicy Deactivate { get; } =
        CreateMutationPolicy(localizer, "DeactivateSuccess");

    public ApiOperationPolicy Restore { get; } =
        CreateMutationPolicy(localizer, "RestoreSuccess");

    public ApiOperationPolicy PermanentlyDelete { get; } =
        CreateMutationPolicy(localizer, "PermanentDeleteSuccess");

    private static ApiOperationPolicy CreateMutationPolicy(
        IStringLocalizer<ShoppingListCategoriesResources> localizer,
        string successMessage)
    {
        return CreatePolicy(localizer, ApiFailureDisplay.Inline, "CatalogChangedError")
            .RefreshOn(ApiErrorKind.NotFound)
            .WithSuccessMessage(localizer[successMessage]);
    }

    private static ApiOperationPolicy CreatePolicy(
        IStringLocalizer<ShoppingListCategoriesResources> localizer,
        ApiFailureDisplay display,
        string validationMessage)
    {
        return new ApiOperationPolicy(display)
            .WithMessage(ApiErrorKind.Unauthorized, localizer["UnauthorizedError"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["ForbiddenError"])
            .WithMessage(ApiErrorKind.NotFound, localizer["NotFoundError"])
            .WithMessage(ApiErrorKind.Validation, localizer[validationMessage])
            .WithMessage(ApiErrorKind.Network, localizer["TransportError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["ServerError"]);
    }
}
