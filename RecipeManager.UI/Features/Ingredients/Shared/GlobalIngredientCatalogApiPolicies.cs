using Microsoft.Extensions.Localization;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.Shared;

public sealed class GlobalIngredientCatalogApiPolicies(
    IStringLocalizer<GlobalIngredientsResources> localizer)
{
    public ApiOperationPolicy LoadCatalog { get; } =
        CreateLoadPolicy(localizer);

    public ApiOperationPolicy LoadFilterOptions { get; } =
        CreateLoadPolicy(localizer);

    private static ApiOperationPolicy CreateLoadPolicy(
        IStringLocalizer<GlobalIngredientsResources> localizer)
    {
        return new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithMessage(ApiErrorKind.Unauthorized, localizer["SignInRequired"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["CatalogForbidden"])
            .WithMessage(ApiErrorKind.Validation, localizer["InvalidListQuery"])
            .WithMessage(ApiErrorKind.Network, localizer["NetworkError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["UnexpectedError"]);
    }
}
