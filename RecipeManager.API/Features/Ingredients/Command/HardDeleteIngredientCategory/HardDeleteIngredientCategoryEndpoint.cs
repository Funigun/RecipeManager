using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.Ingredients.Command.HardDeleteIngredientCategory;

public sealed class HardDeleteIngredientCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardDelete<HardDeleteIngredientCategoryRequest>(IngredientsGroup.PermanentCategoryRoute, Handle)
                 .WithName("HardDeleteIngredientCategory")
                 .WithDescription("Permanently deletes an unassigned inactive ingredient classification category")
                 .WithTags(IngredientsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        [FromServices] HardDeleteIngredientCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<HardDeleteIngredientCategoryResponse> result = await commandHandler.Handle(
            new HardDeleteIngredientCategoryCommand(new HardDeleteIngredientCategoryRequest(categoryId)),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
