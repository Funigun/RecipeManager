using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.Ingredients.Command.RenameIngredientCategory;

public sealed class RenameIngredientCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPut<RenameIngredientCategoryRequest>(IngredientsGroup.CategoryByIdRoute, Handle)
                 .WithName("RenameIngredientCategory")
                 .WithDescription("Renames an ingredient classification category")
                 .WithTags(IngredientsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        RenameIngredientCategoryRequest request,
        [FromServices] RenameIngredientCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<RenameIngredientCategoryResponse> result = await commandHandler.Handle(
            new RenameIngredientCategoryCommand(categoryId, request),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
