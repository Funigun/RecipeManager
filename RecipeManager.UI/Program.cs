using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using OpenTelemetry.Logs;
using RecipeManager.UI;
using RecipeManager.UI.Features.Account.Login;
using RecipeManager.UI.Features.Account.Logout;
using RecipeManager.UI.Features.Account.Register;
using RecipeManager.UI.Features.Account.Shared;
using RecipeManager.UI.Features.Ingredients;
using RecipeManager.UI.Features.MealPlanner;
using RecipeManager.UI.Features.Recipes;
using RecipeManager.UI.Features.Units.Shared;
using RecipeManager.UI.Shared.Api;
using RecipeManager.UI.Shared.Appearance;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

Uri appBaseAddress = new(builder.HostEnvironment.BaseAddress);
Uri identityApiBaseAddress = new(appBaseAddress, "_api/recipe-manager-identity-api/");
Uri coreApiBaseAddress = new(appBaseAddress, "_api/recipe-manager-api/");
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = identityApiBaseAddress });
builder.Services.AddScoped<UnitsApiClient>(services =>
    new UnitsApiClient(
        new HttpClient { BaseAddress = coreApiBaseAddress },
        services.GetRequiredService<UiAuthenticationStateProvider>()));
builder.Services.AddScoped<UnitApiPolicies>();
builder.Services.AddScoped<SignInApiClient>();
builder.Services.AddScoped<LogoutApiClient>();
builder.Services.AddScoped<RegistrationApiClient>();
builder.Services.AddIngredients(appBaseAddress);
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<UiAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(services =>
    services.GetRequiredService<UiAuthenticationStateProvider>());
builder.Services.AddMealPlanner(builder.HostEnvironment.BaseAddress);
builder.Services.AddRecipes(appBaseAddress);
builder.Services.AddMudServices();
builder.Services.AddLocalization();
builder.Services.AddScoped<ApiRequestExecutor>();
builder.Services.AddScoped<AuthenticationApiPolicies>();
builder.Services.AddScoped<ThemeService>();

if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
{
    builder.Logging.AddOpenTelemetry(logging =>
    {
        logging.IncludeFormattedMessage = true;
        logging.IncludeScopes = true;
        logging.AddOtlpExporter();
    });
}

await builder.Build().RunAsync();
