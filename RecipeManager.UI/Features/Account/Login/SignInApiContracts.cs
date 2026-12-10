namespace RecipeManager.UI.Features.Account.Login;

public sealed record SignInRequest(string UserName, string Password);

public sealed record SignInResponse(string Token, string RefreshToken, DateTime ExpirationDate);
