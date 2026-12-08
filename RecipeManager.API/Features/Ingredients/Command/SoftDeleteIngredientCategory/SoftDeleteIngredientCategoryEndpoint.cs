using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.Ingredients.Command.SoftDeleteIngredientCategory;

public sealed class SoftDeleteIngredientCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardDelete<SoftDeleteIngredientCategoryRequest>(IngredientsGroup.CategoryByIdRoute, Handle)
                 .WithName("SoftDeleteIngredientCategory")
                 .WithDescription("Marks an ingredient classification category as inactive")
                 .WithTags(IngredientsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        [FromServices] SoftDeleteIngredientCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<SoftDeleteIngredientCategoryResponse> result = await commandHandler.Handle(
            new SoftDeleteIngredientCategoryCommand(new SoftDeleteIngredientCategoryRequest(categoryId)),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
