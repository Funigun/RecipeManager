using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.MealPlanner.Categories.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.MealPlanner.Categories.Shared;

public sealed class MealCategoryApiPolicies(IStringLocalizer<MealCategoriesView> localizer)
{
    public ApiOperationPolicy Load { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline);

    public ApiOperationPolicy Create { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .MapValidationFor(nameof(CreateMealCategoryFormModel.Name));

    public ApiOperationPolicy ChangeState { get; } =
        new ApiOperationPolicy()
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .WithMessage(ApiErrorKind.Conflict, localizer["CategoryStateChanged"])
            .RefreshOn(ApiErrorKind.NotFound, ApiErrorKind.Conflict);

    public ApiOperationPolicy HardDelete { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithMessage(ApiErrorKind.Conflict, localizer["CategoryInUse"])
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .SnackbarOn(ApiErrorKind.NotFound)
            .RefreshOn(ApiErrorKind.Conflict, ApiErrorKind.NotFound)
            .CloseOn(ApiErrorKind.NotFound);
}
