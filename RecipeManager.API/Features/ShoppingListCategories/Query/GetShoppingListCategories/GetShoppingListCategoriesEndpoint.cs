using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategories;

public sealed class GetShoppingListCategoriesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<GetShoppingListCategoriesResponse>(ShoppingListCategoriesGroup.Route, Handle)
                 .WithName("GetShoppingListCategories")
                 .WithDescription("Gets the global shopping-list category catalog")
                 .WithTags(ShoppingListCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<Ok<GetShoppingListCategoriesResponse>, ValidationProblem, ProblemHttpResult>> Handle(
        string? status,
        [FromServices] GetShoppingListCategoriesQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        Result<GetShoppingListCategoriesResponse> result = await queryHandler.Handle(
            new GetShoppingListCategoriesQuery(status),
            cancellationToken);
        return result.ToHttpResult(response => TypedResults.Ok(response));
    }
}
