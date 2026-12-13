using Microsoft.Extensions.Localization;
using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog;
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
}
