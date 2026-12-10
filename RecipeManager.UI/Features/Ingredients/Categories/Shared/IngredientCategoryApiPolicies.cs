using Microsoft.Extensions.Localization;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.Categories.Shared;

public sealed class IngredientCategoryApiPolicies(
    IStringLocalizer<IngredientCategoriesView> localizer)
{
    public ApiOperationPolicy Load { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["CatalogForbidden"])
            .WithMessage(ApiErrorKind.Validation, localizer["InvalidListQuery"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy Save { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .MapValidationFor("Name")
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["ActionForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .WithMessage(ApiErrorKind.Validation, localizer["NameValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy Action { get; } =
        new ApiOperationPolicy()
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["ActionForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .WithMessage(ApiErrorKind.Validation, error => GetActionValidationMessage(error, localizer))
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    private static string GetActionValidationMessage(
        ApiError error,
        IStringLocalizer<IngredientCategoriesView> localizer)
    {
        bool assigned = error.ValidationErrors?.Values
                            .SelectMany(messages => messages)
                            .Any(message => message.Contains(
                                "assigned to ingredients",
                                StringComparison.OrdinalIgnoreCase))
                        == true;
        return localizer[assigned ? "AssignedCategory" : "InvalidCategoryState"];
    }
}
