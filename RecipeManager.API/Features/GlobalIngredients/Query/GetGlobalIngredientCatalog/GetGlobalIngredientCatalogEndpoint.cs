using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Features.Ingredients;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.GlobalIngredients.Query.GetGlobalIngredientCatalog;

public sealed class GetGlobalIngredientCatalogEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<GetGlobalIngredientCatalogResponse>(GlobalIngredientsGroup.Route, Handle)
                 .WithName("GetGlobalIngredientCatalog")
                 .WithDescription("Gets the paged global ingredient catalog")
                 .WithTags(GlobalIngredientsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesValidationProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<Results<Ok<GetGlobalIngredientCatalogResponse>, ValidationProblem, ProblemHttpResult>> Handle(
        [FromQuery] string? status,
        [FromQuery] string? name,
        [FromQuery] Guid[]? shoppingListCategoryIds,
        [FromQuery] Guid[]? classificationCategoryIds,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortDirection,
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        [FromServices] GetGlobalIngredientCatalogQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        GetGlobalIngredientCatalogRequest request = new(
            status,
            name,
            shoppingListCategoryIds,
            classificationCategoryIds,
            sortBy,
            sortDirection,
            page,
            pageSize);
        Result<GetGlobalIngredientCatalogResponse> result = await queryHandler.Handle(request, cancellationToken);
        return result.ToHttpResult(TypedResults.Ok);
    }
}
