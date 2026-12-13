using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Contracts;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategories;

public sealed class GetIngredientCategoriesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<GetIngredientCategoriesResponse>(IngredientsGroup.Route, Handle)
                 .WithName("GetIngredientCategories")
                 .WithDescription("Gets the paged ingredient classification category catalog")
                 .WithTags(IngredientsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<Ok<GetIngredientCategoriesResponse>, ValidationProblem, ProblemHttpResult>> Handle(
        [FromQuery] string? name,
        [FromQuery] string status,
        [AsParameters] RequestParametersDto parameters,
        [FromServices] GetIngredientCategoriesQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        Result<GetIngredientCategoriesResponse> result = await queryHandler.Handle(
            new GetIngredientCategoriesRequest(name, status, parameters),
            cancellationToken);
        return result.ToHttpResult(TypedResults.Ok);
    }
}
