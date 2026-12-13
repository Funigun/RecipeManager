using Microsoft.Extensions.Localization;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

public sealed class RecipeCategoryCatalogApiPolicies(
    IStringLocalizer<ListRecipeCategoryCatalogView> localizer)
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
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["EditForbidden"])
            .WithMessage(ApiErrorKind.NotFound, localizer["EditNotFound"])
            .WithMessage(ApiErrorKind.Validation, localizer["EditValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);
}
