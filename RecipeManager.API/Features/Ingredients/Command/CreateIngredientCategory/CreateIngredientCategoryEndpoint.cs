using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.Ingredients.Command.CreateIngredientCategory;

public sealed class CreateIngredientCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPost<CreateIngredientCategoryRequest, CreateIngredientCategoryResponse>(IngredientsGroup.Route, Handle)
                 .WithName("CreateIngredientCategory")
                 .WithDescription("Creates an ingredient classification category")
                 .WithTags(IngredientsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<Results<Created<CreateIngredientCategoryResponse>, ValidationProblem, ProblemHttpResult>> Handle(
        CreateIngredientCategoryRequest request,
        [FromServices] CreateIngredientCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<CreateIngredientCategoryResponse> result = await commandHandler.Handle(
            new CreateIngredientCategoryCommand(request),
            cancellationToken);
        return result.ToHttpResult(response =>
            TypedResults.Created(IngredientsGroup.CategoryById(response.CategoryId), response));
    }
}
