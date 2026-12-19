using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.MealPlanner.Categories.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Shared;

public sealed class MealCategoryApiPolicies(IStringLocalizer<MealCategoriesResources> localizer)
{
    public ApiOperationPolicy Load { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline);

    public ApiOperationPolicy Create { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .MapValidationFor(nameof(CreateMealCategoryFormModel.Name))
            .WithSuccessMessage(localizer["CreateSuccess"]);

    public ApiOperationPolicy SoftDelete { get; } =
        CreateChangeStatePolicy(localizer, "SoftDeleteSuccess");

    public ApiOperationPolicy Restore { get; } =
        CreateChangeStatePolicy(localizer, "RestoreSuccess");

    public ApiOperationPolicy HardDelete { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithSuccessMessage(localizer["HardDeleteSuccess"])
            .WithMessage(ApiErrorKind.Conflict, localizer["CategoryInUse"])
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .RefreshOn(ApiErrorKind.Conflict, ApiErrorKind.NotFound);

    private static ApiOperationPolicy CreateChangeStatePolicy(
        IStringLocalizer<MealCategoriesResources> localizer,
        string successMessage)
    {
        return new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithSuccessMessage(localizer[successMessage])
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .WithMessage(ApiErrorKind.Conflict, localizer["CategoryStateChanged"])
            .RefreshOn(ApiErrorKind.NotFound, ApiErrorKind.Conflict);
    }
}
