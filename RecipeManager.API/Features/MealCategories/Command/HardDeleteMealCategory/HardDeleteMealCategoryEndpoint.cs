using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.MealCategories.Command.HardDeleteMealCategory;

public sealed class HardDeleteMealCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardDelete<HardDeleteMealCategoryCommand>(MealCategoriesGroup.MealCategoryByIdRoute, Handle)
                 .WithName("HardDeleteMealCategory")
                 .WithDescription("Permanently deletes an unused meal category")
                 .WithTags(MealCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status404NotFound)
                 .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Handle(
        Guid mealCategoryId,
        [FromServices] HardDeleteMealCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<MealCategoryId> result = await commandHandler.Handle(
            new HardDeleteMealCategoryCommand(mealCategoryId),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
