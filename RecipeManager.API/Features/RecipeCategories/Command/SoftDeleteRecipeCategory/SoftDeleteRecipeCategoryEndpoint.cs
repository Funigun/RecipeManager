using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.RecipeCategories.Command.SoftDeleteRecipeCategory;

public sealed class SoftDeleteRecipeCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardDelete<SoftDeleteRecipeCategoryRequest>(RecipeCategoriesGroup.CategoryByIdRoute, Handle)
                 .WithName("SoftDeleteRecipeCategory")
                 .WithDescription("Marks a recipe category as inactive")
                 .WithTags(RecipeCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .Produces(StatusCodes.Status204NoContent)
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        [FromServices] SoftDeleteRecipeCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<RecipeCategoryId> result = await commandHandler.Handle(
            new SoftDeleteRecipeCategoryCommand(new SoftDeleteRecipeCategoryRequest(categoryId)),
            cancellationToken);

        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
