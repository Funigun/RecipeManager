using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.Ingredients.Command.RestoreIngredientCategory;

public sealed class RestoreIngredientCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPost<RestoreIngredientCategoryRequest, RestoreIngredientCategoryResponse>(IngredientsGroup.RestoreCategoryRoute, Handle)
                 .WithName("RestoreIngredientCategory")
                 .WithDescription("Restores an inactive ingredient classification category")
                 .WithTags(IngredientsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .Produces<RestoreIngredientCategoryResponse>(StatusCodes.Status200OK)
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<Results<Ok<RestoreIngredientCategoryResponse>, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        [FromServices] RestoreIngredientCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<RestoreIngredientCategoryResponse> result = await commandHandler.Handle(
            new RestoreIngredientCategoryCommand(new RestoreIngredientCategoryRequest(categoryId)),
            cancellationToken);
        return result.ToHttpResult(TypedResults.Ok);
    }
}
