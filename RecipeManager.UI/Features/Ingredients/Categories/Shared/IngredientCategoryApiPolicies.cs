using Microsoft.Extensions.Localization;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.Categories.Shared;

public sealed class IngredientCategoryApiPolicies(
    IStringLocalizer<IngredientCategoriesResources> localizer)
{
    public ApiOperationPolicy Load { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["CatalogForbidden"])
            .WithMessage(ApiErrorKind.Validation, localizer["InvalidListQuery"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy Create { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .MapValidationFor("Name")
            .WithSuccessMessage(localizer["CreatedSuccessfully"])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["ActionForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .WithMessage(ApiErrorKind.Validation, localizer["NameValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy Rename { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .MapValidationFor("Name")
            .WithSuccessMessage(localizer["RenamedSuccessfully"])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["ActionForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .WithMessage(ApiErrorKind.Validation, localizer["NameValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy SoftDelete { get; } =
        CreateActionPolicy(localizer, "DeactivatedSuccessfully");

    public ApiOperationPolicy Restore { get; } =
        CreateActionPolicy(localizer, "RestoredSuccessfully");

    public ApiOperationPolicy PermanentlyDelete { get; } =
        CreateActionPolicy(localizer, "PermanentlyDeletedSuccessfully");

    private static ApiOperationPolicy CreateActionPolicy(
        IStringLocalizer<IngredientCategoriesResources> localizer,
        string successMessage)
    {
        return new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithSuccessMessage(localizer[successMessage])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["ActionForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["CategoryNotFound"])
            .WithMessage(ApiErrorKind.Validation, error => GetActionValidationMessage(error, localizer))
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);
    }

    private static string GetActionValidationMessage(
        ApiError error,
        IStringLocalizer<IngredientCategoriesResources> localizer)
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
