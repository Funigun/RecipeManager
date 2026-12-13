using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.RecipeCategories.Command.UpdateRecipeCategory;

public sealed class UpdateRecipeCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPut<UpdateRecipeCategoryRequest, RecipeCategoryCatalogItemDto>(
                     RecipeCategoriesGroup.CategoryByIdRoute,
                     Handle)
                 .WithName("UpdateRecipeCategory")
                 .WithDescription("Updates a global recipe category")
                 .WithTags(RecipeCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<Results<Ok<RecipeCategoryCatalogItemDto>, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        UpdateRecipeCategoryRequest request,
        [FromServices] UpdateRecipeCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<RecipeCategoryCatalogItemDto> result = await commandHandler.Handle(
            new UpdateRecipeCategoryCommand(categoryId, request),
            cancellationToken);
        return result.ToHttpResult(TypedResults.Ok);
    }
}
