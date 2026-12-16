using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Features.RecipeCategories;
using RecipeManager.Integration.Tests.Common.Users;
using RecipeManager.Integration.Tests.CoreApi.TestFixtures;

namespace RecipeManager.Integration.Tests.CoreApi.RecipeCategories;

[Trait("Core.Api", "RecipeCategories")]
[Collection("RecipeCategories")]
public sealed class CreateRecipeCategoryTests(WebApiFactory apiFactory) : BaseIntegrationTest(apiFactory)
{
    [Fact]
    public async Task Create_TrimsNameAndCreatesActiveCategoryWithEmpty201()
    {
        UseAdmin();
        string name = $"CreateRecipeCategory-{Guid.NewGuid():N}";

        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            RecipeCategoriesGroup.Route,
            new { Name = $"  {name}  ", Type = nameof(RecipeCategoryType.Cuisine) },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        RecipeCategory category = await DbContext.RecipeCategories.SingleAsync(
            item => item.Name == name,
            TestContext.Current.CancellationToken);
        Assert.Equal(RecipeCategoryType.Cuisine, category.Type);
        Assert.Equal(RecipeCategoryStatus.Active, category.Status);
    }

    [Fact]
    public async Task Create_RejectsNameDuplicatedIgnoringCaseAcrossTypesAndStatuses()
    {
        UseAdmin();
        string name = $"DuplicateRecipeCategory-{Guid.NewGuid():N}";
        RecipeCategory existing = RecipeCategory.Create(name, RecipeCategoryType.Events);
        existing.Status = RecipeCategoryStatus.Inactive;
        DbContext.RecipeCategories.Add(existing);
        await DbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            RecipeCategoriesGroup.Route,
            new { Name = $"  {name.ToUpperInvariant()}  ", Type = nameof(RecipeCategoryType.Cuisine) },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails problem = (await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Name", problem.Errors.Keys);
        int duplicateNameCount = await DbContext.RecipeCategories.CountAsync(
            item => item.Name == name,
            TestContext.Current.CancellationToken);
        Assert.Equal(1, duplicateNameCount);
    }

    [Fact]
    public async Task Create_ReportsNameAndTypeValidationErrorsByField()
    {
        UseAdmin();

        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            RecipeCategoriesGroup.Route,
            new { Name = new string('x', 101), Type = "0" },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails problem = (await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Name", problem.Errors.Keys);
        Assert.Contains("Type", problem.Errors.Keys);

        using HttpResponseMessage blankResponse = await HttpClient.PostAsJsonAsync(
            RecipeCategoriesGroup.Route,
            new { Name = "  ", Type = (string?)null },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails blankProblem = (await blankResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, blankResponse.StatusCode);
        Assert.Contains("Name", blankProblem.Errors.Keys);
        Assert.Contains("Type", blankProblem.Errors.Keys);

        using HttpResponseMessage missingNameResponse = await HttpClient.PostAsJsonAsync(
            RecipeCategoriesGroup.Route,
            new Dictionary<string, string?> { ["Type"] = nameof(RecipeCategoryType.Cuisine) },
            TestContext.Current.CancellationToken);
        ValidationProblemDetails missingNameProblem = (await missingNameResponse.Content
            .ReadFromJsonAsync<ValidationProblemDetails>(TestContext.Current.CancellationToken))!;

        Assert.Equal(HttpStatusCode.BadRequest, missingNameResponse.StatusCode);
        Assert.Contains("Name", missingNameProblem.Errors.Keys);
    }

    [Fact]
    public async Task Create_RejectsRegularUserWithoutChangingCatalog()
    {
        UseRegularUser();
        string name = $"UnauthorizedRecipeCategory-{Guid.NewGuid():N}";
        int countBefore = await DbContext.RecipeCategories.CountAsync(TestContext.Current.CancellationToken);

        using HttpResponseMessage response = await HttpClient.PostAsJsonAsync(
            RecipeCategoriesGroup.Route,
            new { Name = name, Type = nameof(RecipeCategoryType.Cuisine) },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.False(await DbContext.RecipeCategories.AnyAsync(
            item => item.Name == name,
            TestContext.Current.CancellationToken));
        Assert.Equal(countBefore, await DbContext.RecipeCategories.CountAsync(TestContext.Current.CancellationToken));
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
