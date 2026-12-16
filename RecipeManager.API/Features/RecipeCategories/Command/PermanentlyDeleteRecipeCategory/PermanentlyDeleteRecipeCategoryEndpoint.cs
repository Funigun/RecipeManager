using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.RecipeCategories.Command.PermanentlyDeleteRecipeCategory;

public sealed class PermanentlyDeleteRecipeCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardDelete<PermanentlyDeleteRecipeCategoryRequest>(
                     RecipeCategoriesGroup.PermanentlyDeleteCategoryRoute,
                     Handle)
                 .WithName("PermanentlyDeleteRecipeCategory")
                 .WithDescription("Permanently deletes an inactive recipe category with no recipe assignments")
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
        [FromServices] PermanentlyDeleteRecipeCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<RecipeCategoryId> result = await commandHandler.Handle(
            new PermanentlyDeleteRecipeCategoryCommand(
                new PermanentlyDeleteRecipeCategoryRequest(categoryId)),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
