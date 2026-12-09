using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.MealCategories.Command.RestoreMealCategory;

public sealed class RestoreMealCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPost<RestoreMealCategoryCommand, MealCategoryDto>(
                     MealCategoriesGroup.RestoreRoute,
                     Handle,
                     StatusCodes.Status200OK)
                 .WithName("RestoreMealCategory")
                 .WithDescription("Restores a soft-deleted meal category")
                 .WithTags(MealCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status404NotFound)
                 .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<Results<Ok<MealCategoryDto>, ValidationProblem, ProblemHttpResult>> Handle(
        Guid mealCategoryId,
        [FromServices] RestoreMealCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<MealCategoryDto> result = await commandHandler.Handle(
            new RestoreMealCategoryCommand(mealCategoryId),
            cancellationToken);
        return result.ToHttpResult(response => TypedResults.Ok(response));
    }
}
