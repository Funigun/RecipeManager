using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Domain.Recipes.ValueObjects;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Features.RecipeCategories;
using RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.RecipeCategories;

[Trait("Core.Api", "RecipeCategories")]
[Collection("RecipeCategories")]
public sealed class UpdateRecipeCategoryTests(WebApiFactory apiFactory) : BaseIntegrationTest(apiFactory)
{
    [Fact]
    public async Task Update_TrimsFieldsAndReturnsUpdatedCatalogItemWithoutChangingAssignmentsOrStatus()
    {
        UseAdmin();
        string prefix = $"UpdateRecipeCategory-{Guid.NewGuid():N}";
        RecipeCategory category = RecipeCategory.Create($"{prefix}-Old", RecipeCategoryType.Events);
        category.Status = RecipeCategoryStatus.Inactive;
        Unit unit = await DbContext.Units.FirstAsync(TestContext.Current.CancellationToken);
        Recipe recipe = CreateRecipeWithCategory(category, unit);
        DbContext.RecipeCategories.Add(category);
        DbContext.Recipes.Add(recipe);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        string updatedName = $"{prefix}-New";
        using HttpResponseMessage response = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            new { Name = $"  {updatedName}  ", Type = nameof(RecipeCategoryType.Cuisine) },
            TestContext.Current.CancellationToken);
        RecipeCategoryCatalogItemDto updated = (await response.Content
            .ReadFromJsonAsync<RecipeCategoryCatalogItemDto>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(category.Id.Value, updated.Id);
        Assert.Equal(updatedName, updated.Name);
        Assert.Equal(nameof(RecipeCategoryType.Cuisine), updated.Type);
        Assert.Equal(nameof(RecipeCategoryStatus.Inactive), updated.Status);
        Assert.True(updated.IsInUse);
        Assert.True(updated.Actions.CanView);
        Assert.True(updated.Actions.CanEdit);
        Assert.True(updated.Actions.CanRestore);
        Assert.False(updated.Actions.CanSoftDelete);
        Assert.False(updated.Actions.CanPermanentlyDelete);
        Assert.True(await DbContext.Recipes.AnyAsync(
            candidate => candidate.Categories.Any(recipeCategory => recipeCategory.Id == category.Id),
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Update_RejectsCaseInsensitiveDuplicateAcrossTypesAndStatuses()
    {
        UseAdmin();
        string duplicateName = $"DuplicateUpdateRecipeCategory-{Guid.NewGuid():N}";
        RecipeCategory target = RecipeCategory.Create($"Target-{Guid.NewGuid():N}", RecipeCategoryType.Events);
        RecipeCategory other = RecipeCategory.Create(duplicateName, RecipeCategoryType.Cuisine);
        other.Status = RecipeCategoryStatus.Inactive;
        DbContext.RecipeCategories.AddRange(target, other);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage response = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(target.Id.Value),
            new { Name = $" {duplicateName.ToUpperInvariant()} ", Type = nameof(RecipeCategoryType.Course) },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails problem = (await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Name", problem.Errors.Keys);
        RecipeCategory unchanged = await DbContext.RecipeCategories.AsNoTracking()
            .SingleAsync(candidate => candidate.Id == target.Id, TestContext.Current.CancellationToken);
        Assert.StartsWith("Target-", unchanged.Name, StringComparison.Ordinal);
        Assert.Equal(RecipeCategoryType.Events, unchanged.Type);
    }

    [Fact]
    public async Task Update_ReportsFieldValidationErrorsAndLeavesCategoryUnchanged()
    {
        UseAdmin();
        RecipeCategory category = RecipeCategory.Create(
            $"ValidationUpdateRecipeCategory-{Guid.NewGuid():N}",
            RecipeCategoryType.Events);
        DbContext.RecipeCategories.Add(category);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage response = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            new { Name = new string('x', 101), Type = "0" },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails problem = (await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Name", problem.Errors.Keys);
        Assert.Contains("Type", problem.Errors.Keys);
        RecipeCategory unchanged = await DbContext.RecipeCategories.AsNoTracking()
            .SingleAsync(candidate => candidate.Id == category.Id, TestContext.Current.CancellationToken);
        Assert.Equal(category.Name, unchanged.Name);
        Assert.Equal(RecipeCategoryType.Events, unchanged.Type);

        using HttpResponseMessage blankResponse = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            new { Name = "  ", Type = (string?)null },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails blankProblem = (await blankResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, blankResponse.StatusCode);
        Assert.Contains("Name", blankProblem.Errors.Keys);
        Assert.Contains("Type", blankProblem.Errors.Keys);

        using HttpResponseMessage missingNameResponse = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            new Dictionary<string, string?> { ["Type"] = nameof(RecipeCategoryType.Cuisine) },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails missingNameProblem = (await missingNameResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, missingNameResponse.StatusCode);
        Assert.Contains("Name", missingNameProblem.Errors.Keys);

        using HttpResponseMessage missingTypeResponse = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            new Dictionary<string, string?> { ["Name"] = "Valid recipe category" },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails missingTypeProblem = (await missingTypeResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, missingTypeResponse.StatusCode);
        Assert.Contains("Type", missingTypeProblem.Errors.Keys);
    }

    [Fact]
    public async Task Update_ExcludesCurrentCategoryFromDuplicateCheck()
    {
        UseAdmin();
        string name = $"SameUpdateRecipeCategory-{Guid.NewGuid():N}";
        RecipeCategory category = RecipeCategory.Create(name, RecipeCategoryType.Events);
        DbContext.RecipeCategories.Add(category);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage response = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(category.Id.Value),
            new { Name = $" {name.ToUpperInvariant()} ", Type = nameof(RecipeCategoryType.MealType) },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        RecipeCategory updated = await DbContext.RecipeCategories.AsNoTracking()
            .SingleAsync(candidate => candidate.Id == category.Id, TestContext.Current.CancellationToken);
        Assert.Equal(name.ToUpperInvariant(), updated.Name);
        Assert.Equal(RecipeCategoryType.MealType, updated.Type);
    }

    [Fact]
    public async Task Update_RequiresAdminAndReturnsNotFoundBeforeValidating()
    {
        UseRegularUser();
        using HttpResponseMessage forbiddenResponse = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(Guid.NewGuid()),
            new { Name = "Changed", Type = nameof(RecipeCategoryType.Events) },
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenResponse.StatusCode);

        UseAdmin();
        using HttpResponseMessage notFoundResponse = await HttpClient.PutAsJsonAsync(
            RecipeCategoriesGroup.CategoryById(Guid.NewGuid()),
            new { Name = " ", Type = (string?)null },
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, notFoundResponse.StatusCode);
    }

    private static Recipe CreateRecipeWithCategory(RecipeCategory category, Unit unit)
    {
        RecipeNutrition nutrition = new()
        {
            BasisAmount = 1,
            BasisUnit = unit
        };
        Recipe recipe = Recipe.Create(
            $"recipe-category-owner-{Guid.NewGuid():N}",
            "Recipe category update test recipe",
            RecipeAmount.Create(1, unit),
            1,
            RecipeDifficulty.Easy,
            nutrition);
        recipe.AddCategory(category);
        return recipe;
    }

    private void UseAdmin()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedAdmin()));
    }

    private void UseRegularUser()
    {
        HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            TokenMockFactory.GenerateJwtToken(UserMockFactory.CreateMockedUser()));
    }
}
