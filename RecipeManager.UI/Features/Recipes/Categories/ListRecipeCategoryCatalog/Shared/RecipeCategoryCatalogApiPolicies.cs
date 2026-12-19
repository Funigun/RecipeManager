using Microsoft.Extensions.Localization;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

public sealed class RecipeCategoryCatalogApiPolicies(
    IStringLocalizer<RecipeCategoryCatalogResources> localizer)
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
            .MapValidationFor("Name", "Type")
            .WithSuccessMessage(localizer["CreatedSuccessfully"])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["CreateForbidden"])
            .WithMessage(ApiErrorKind.Validation, localizer["CreateValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy Update { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .MapValidationFor("Name", "Type")
            .WithSuccessMessage(localizer["UpdatedSuccessfully"])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["EditForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["EditNotFound"])
            .WithMessage(ApiErrorKind.Validation, localizer["EditValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy SoftDelete(string categoryName) =>
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithSuccessMessage(localizer["SoftDeletedSuccessfully", categoryName])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SoftDeleteSignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["SoftDeleteForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["SoftDeleteNotFound"])
            .WithMessage(ApiErrorKind.Validation, localizer["SoftDeleteValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy Restore(string categoryName) =>
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithSuccessMessage(localizer["RestoredSuccessfully", categoryName])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["RestoreSignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["RestoreForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["RestoreNotFound"])
            .WithMessage(ApiErrorKind.Validation, localizer["RestoreValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);

    public ApiOperationPolicy PermanentlyDelete(string categoryName) =>
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithSuccessMessage(localizer["PermanentlyDeletedSuccessfully", categoryName])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["PermanentDeleteSignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["PermanentDeleteForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["PermanentDeleteNotFound"])
            .WithMessage(ApiErrorKind.Validation, localizer["PermanentDeleteValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);
}
