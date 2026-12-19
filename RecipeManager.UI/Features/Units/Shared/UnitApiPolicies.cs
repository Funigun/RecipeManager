using Microsoft.Extensions.Localization;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Units.Shared;

public sealed class UnitApiPolicies(IStringLocalizer<UnitsResources> localizer)
{
    public ApiOperationPolicy Load { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithMessage(ApiErrorKind.Validation, localizer["LoadError"])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["LoadError"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["LoadError"])
            .WithMessage(ApiErrorKind.NotFound, localizer["LoadError"])
            .WithMessage(ApiErrorKind.Network, localizer["LoadError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["LoadError"]);

    public ApiOperationPolicy OpenEditor { get; } =
        new ApiOperationPolicy()
            .WithMessage(ApiErrorKind.Validation, localizer["LoadUnitError"])
            .WithMessage(ApiErrorKind.Unauthorized, localizer["LoadUnitError"])
            .WithMessage(ApiErrorKind.Forbidden, localizer["LoadUnitError"])
            .WithMessage(ApiErrorKind.NotFound, localizer["LoadUnitError"])
            .WithMessage(ApiErrorKind.Network, localizer["LoadUnitError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["LoadUnitError"]);

    public ApiOperationPolicy Create { get; } = CreateSavePolicy(localizer)
        .WithSuccessMessage(localizer["UnitCreated"]);

    public ApiOperationPolicy Update { get; } = CreateSavePolicy(localizer)
        .WithSuccessMessage(localizer["UnitUpdated"]);

    private static ApiOperationPolicy CreateSavePolicy(IStringLocalizer<UnitsResources> localizer)
    {
        return new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .MapValidationFor(
                "Name",
                "ShortName",
                "PluralName",
                "PluralShortName",
                "Group",
                "IsReferenceUnit",
                "ConversionFactor")
            .WithMessage(ApiErrorKind.Validation, localizer["ValidationFailed"])
            .WithMessage(ApiErrorKind.Network, localizer["SaveError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["SaveError"]);
    }

    public ApiOperationPolicy Delete { get; } = CreateDeletePolicy(localizer);

    private static ApiOperationPolicy CreateDeletePolicy(IStringLocalizer<UnitsResources> localizer)
    {
        return new ApiOperationPolicy()
            .WithMessage(
                ApiErrorKind.Validation,
                error => GetDeleteMessage(error, localizer))
            .WithMessage(ApiErrorKind.Network, localizer["DeleteError"])
            .WithMessage(ApiErrorKind.Unexpected, localizer["DeleteError"])
            .WithSuccessMessage(localizer["UnitDeleted"]);
    }

    private static string GetDeleteMessage(ApiError error, IStringLocalizer<UnitsResources> localizer)
    {
        string[] messages = error.ValidationErrors?.Values.SelectMany(value => value).ToArray() ?? [];
        if (messages.Any(message =>
                message.Contains("Cannot delete a group's reference unit", StringComparison.Ordinal)))
        {
            return localizer["DeleteReferenceUnitError"];
        }

        return messages.Any(message =>
            message.Contains("unit that is in use", StringComparison.OrdinalIgnoreCase))
            ? localizer["DeleteUnitInUseError"]
            : localizer["DeleteError"];
    }
}
