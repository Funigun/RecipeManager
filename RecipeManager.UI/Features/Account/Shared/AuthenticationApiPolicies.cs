using Microsoft.Extensions.Localization;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Account.Shared;

public sealed class AuthenticationApiPolicies(
    IStringLocalizer<AuthenticationDialog> authenticationLocalizer,
    IStringLocalizer<Layout.MainLayout> layoutLocalizer)
{
    public ApiOperationPolicy SignIn { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithMessage(ApiErrorKind.Validation, authenticationLocalizer["SignInFailed"])
            .WithMessage(ApiErrorKind.Unauthorized, authenticationLocalizer["SignInFailed"])
            .WithMessage(ApiErrorKind.Forbidden, authenticationLocalizer["SignInFailed"])
            .WithMessage(ApiErrorKind.NotFound, authenticationLocalizer["SignInFailed"])
            .WithMessage(ApiErrorKind.Conflict, authenticationLocalizer["SignInFailed"])
            .WithMessage(ApiErrorKind.Network, authenticationLocalizer["SignInRequestFailed"])
            .WithMessage(ApiErrorKind.Unexpected, authenticationLocalizer["SignInRequestFailed"]);

    public ApiOperationPolicy Registration { get; } =
        new ApiOperationPolicy(ApiFailureDisplay.Inline)
            .WithMessage(ApiErrorKind.Validation, authenticationLocalizer["RegistrationFailed"])
            .WithMessage(ApiErrorKind.Unauthorized, authenticationLocalizer["RegistrationFailed"])
            .WithMessage(ApiErrorKind.Forbidden, authenticationLocalizer["RegistrationFailed"])
            .WithMessage(ApiErrorKind.NotFound, authenticationLocalizer["RegistrationFailed"])
            .WithMessage(ApiErrorKind.Conflict, authenticationLocalizer["RegistrationFailed"])
            .WithMessage(ApiErrorKind.Network, authenticationLocalizer["RegistrationRequestFailed"])
            .WithMessage(ApiErrorKind.Unexpected, authenticationLocalizer["RegistrationRequestFailed"]);

    public ApiOperationPolicy Logout { get; } =
        new ApiOperationPolicy()
            .WithMessage(ApiErrorKind.Validation, layoutLocalizer["LogoutFailed"])
            .WithMessage(ApiErrorKind.Unauthorized, layoutLocalizer["LogoutFailed"])
            .WithMessage(ApiErrorKind.Forbidden, layoutLocalizer["LogoutFailed"])
            .WithMessage(ApiErrorKind.NotFound, layoutLocalizer["LogoutFailed"])
            .WithMessage(ApiErrorKind.Conflict, layoutLocalizer["LogoutFailed"])
            .WithMessage(ApiErrorKind.Network, layoutLocalizer["LogoutFailed"])
            .WithMessage(ApiErrorKind.Unexpected, layoutLocalizer["LogoutFailed"]);
}
