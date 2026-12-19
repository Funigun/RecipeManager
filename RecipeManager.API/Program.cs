using System.Reflection;
using System.Text.Json.Serialization.Metadata;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Features.GlobalIngredients.Query.GetGlobalIngredientCatalog;
using RecipeManager.Api.Features.Ingredients.Command.CreateIngredientCategory;
using RecipeManager.Api.Features.Ingredients.Command.HardDeleteIngredientCategory;
using RecipeManager.Api.Features.Ingredients.Command.RenameIngredientCategory;
using RecipeManager.Api.Features.Ingredients.Command.RestoreIngredientCategory;
using RecipeManager.Api.Features.Ingredients.Command.SoftDeleteIngredientCategory;
using RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategories;
using RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategoriesOptions;
using RecipeManager.Api.Features.MealCategories.Command.CreateMealCategory;
using RecipeManager.Api.Features.MealCategories.Command.HardDeleteMealCategory;
using RecipeManager.Api.Features.MealCategories.Command.RestoreMealCategory;
using RecipeManager.Api.Features.MealCategories.Command.SoftDeleteMealCategory;
using RecipeManager.Api.Features.MealCategories.Query.GetMealCategories;
using RecipeManager.Api.Features.MealCategories.Query.GetMealCategoriesForDropdown;
using RecipeManager.Api.Features.RecipeCategories.Command.CreateRecipeCategory;
using RecipeManager.Api.Features.RecipeCategories.Command.PermanentlyDeleteRecipeCategory;
using RecipeManager.Api.Features.RecipeCategories.Command.RestoreRecipeCategory;
using RecipeManager.Api.Features.RecipeCategories.Command.SoftDeleteRecipeCategory;
using RecipeManager.Api.Features.RecipeCategories.Command.UpdateRecipeCategory;
using RecipeManager.Api.Features.RecipeCategories.Query.GetActiveRecipeCategoryOptions;
using RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;
using RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryTypes;
using RecipeManager.Api.Features.ShoppingListCategories.Command.CreateShoppingListCategory;
using RecipeManager.Api.Features.ShoppingListCategories.Command.PermanentlyDeleteShoppingListCategory;
using RecipeManager.Api.Features.ShoppingListCategories.Command.ReorderShoppingListCategories;
using RecipeManager.Api.Features.ShoppingListCategories.Command.RestoreShoppingListCategory;
using RecipeManager.Api.Features.ShoppingListCategories.Command.SoftDeleteShoppingListCategory;
using RecipeManager.Api.Features.ShoppingListCategories.Query.GetActiveShoppingListCategoryOptions;
using RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategoriesOptions;
using RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategories;
using RecipeManager.Api.Features.Units.Command.CreateUnit;
using RecipeManager.Api.Features.Units.Command.DeleteUnit;
using RecipeManager.Api.Features.Units.Command.UpdateUnit;
using RecipeManager.Api.Features.Units.Query.GetAllUnits;
using RecipeManager.Api.Features.Units.Query.GetPrimaryUnits;
using RecipeManager.Api.Features.Units.Query.GetUnitById;
using RecipeManager.Api.Features.Units.Query.GetUnitsForDropdown;
using RecipeManager.Api.Persistance;
using RecipeManager.Api.Persistance.Cache;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared;
using RecipeManager.ServiceDefaults;
using Scalar.AspNetCore;
using Serilog;
using StackExchange.Redis;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

Assembly assembly = Assembly.GetExecutingAssembly();

Log.Logger = new LoggerConfiguration().ReadFrom
             .Configuration(new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                .Build())
             .CreateLogger();

try
{
    Log.Information("Starting Recipe Manager API");

    builder.AddConfiguration();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("RecipeManagerCorsPolicy", policy =>
        {
            policy.WithOrigins("https://localhost:7000")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    builder.Services.AddSerilog();
    builder.AddServiceDefaults("recipe-manager-api");

    builder.Services.AddOpenApi("v1", options =>
    {
        options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_1;
        options.CreateSchemaReferenceId = (JsonTypeInfo typeInfo) =>
        {
            return typeInfo.Type.FullName;
        };
    });

    builder.Services.AddSharedServices()
                    .AddAuthorizationPolicies(assembly)
                    .AddValidatorsFromAssembly(assembly);

    builder.Services.AddScoped<CreateUnitCommandHandler>();
    builder.Services.AddScoped<CreateMealCategoryCommandHandler>();
    builder.Services.AddScoped<SoftDeleteMealCategoryCommandHandler>();
    builder.Services.AddScoped<RestoreMealCategoryCommandHandler>();
    builder.Services.AddScoped<HardDeleteMealCategoryCommandHandler>();
    builder.Services.AddScoped<GetMealCategoriesQueryHandler>();
    builder.Services.AddScoped<GetMealCategoriesForDropdownQueryHandler>();
    builder.Services.AddScoped<GetRecipeCategoryCatalogQueryHandler>();
    builder.Services.AddScoped<GetActiveRecipeCategoryOptionsQueryHandler>();
    builder.Services.AddScoped<GetRecipeCategoryTypesQueryHandler>();
    builder.Services.AddScoped<CreateRecipeCategoryCommandHandler>();
    builder.Services.AddScoped<PermanentlyDeleteRecipeCategoryCommandHandler>();
    builder.Services.AddScoped<RestoreRecipeCategoryCommandHandler>();
    builder.Services.AddScoped<SoftDeleteRecipeCategoryCommandHandler>();
    builder.Services.AddScoped<UpdateRecipeCategoryCommandHandler>();
    builder.Services.AddScoped<DeleteUnitCommandHandler>();
    builder.Services.AddScoped<UpdateUnitCommandHandler>();
    builder.Services.AddScoped<GetAllUnitsQueryHandler>();
    builder.Services.AddScoped<GetPrimaryUnitsQueryHandler>();
    builder.Services.AddScoped<GetUnitByIdQueryHandler>();
    builder.Services.AddScoped<GetUnitsForDropdownQueryHandler>();
    builder.Services.AddScoped<GetIngredientCategoriesQueryHandler>();
    builder.Services.AddScoped<GetIngredientCategoriesOptionsQueryHandler>();
    builder.Services.AddScoped<GetGlobalIngredientCatalogQueryHandler>();
    builder.Services.AddScoped<CreateIngredientCategoryCommandHandler>();
    builder.Services.AddScoped<RenameIngredientCategoryCommandHandler>();
    builder.Services.AddScoped<SoftDeleteIngredientCategoryCommandHandler>();
    builder.Services.AddScoped<RestoreIngredientCategoryCommandHandler>();
    builder.Services.AddScoped<HardDeleteIngredientCategoryCommandHandler>();
    builder.Services.AddScoped<GetShoppingListCategoriesQueryHandler>();
    builder.Services.AddScoped<GetActiveShoppingListCategoryOptionsQueryHandler>();
    builder.Services.AddScoped<GetShoppingListCategoriesOptionsQueryHandler>();
    builder.Services.AddScoped<CreateShoppingListCategoryCommandHandler>();
    builder.Services.AddScoped<ReorderShoppingListCategoriesCommandHandler>();
    builder.Services.AddScoped<SoftDeleteShoppingListCategoryCommandHandler>();
    builder.Services.AddScoped<RestoreShoppingListCategoryCommandHandler>();
    builder.Services.AddScoped<PermanentlyDeleteShoppingListCategoryCommandHandler>();

    builder.Services.AddPersistance(builder.Configuration);

    builder.AddRedisClient("Cache");
    IConnectionMultiplexer? redis = null;

    try
    {
        redis = builder.Services.BuildServiceProvider().GetService<IConnectionMultiplexer>();
    }
    catch(Exception e)
    {

    }

    if (redis is not null)
    {
        builder.Services.AddStackExchangeRedisCache(opt => opt.ConnectionMultiplexerFactory = () => Task.FromResult(redis));
        builder.Services.AddHybridCache(options => options.DefaultEntryOptions = new HybridCacheEntryOptions
        {
            Flags = HybridCacheEntryFlags.DisableLocalCache
        });
    }
    else
    {
        builder.Services.AddHybridCache();
    }

    builder.Services.AddSingleton<ICacheService, HybridCacheService>();

    builder.Services.ConfigureAuthentication(builder.Configuration)
                    .AddAuthorizationBuilder()
                    .AddPolicy("RecipeManagerPolicy", policy =>
                    {
                        policy.RequireAuthenticatedUser();
                    });

    WebApplication app = builder.Build();

    Log.Information("Applying database migrations");
    await using (AsyncServiceScope scope = app.Services.CreateAsyncScope())
    {
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
    }

    Log.Information("Database migrations applied");

    app.UseMiddlewares();
    app.UseRouting();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options => options.ConfigureScalarOptions());
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseSerilogRequestLogging();
    app.UseCors("RecipeManagerCorsPolicy");
    app.MapDefaultEndpoints();
    app.MapEndpoints(assembly);
    app.UseAuthorization();

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "API startup failed");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}

namespace RecipeManager.Api
{
    public abstract partial class Program
    {
    }
}
