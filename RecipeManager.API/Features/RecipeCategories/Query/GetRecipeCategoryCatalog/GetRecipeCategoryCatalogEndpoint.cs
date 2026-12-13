using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Features.RecipeCategories;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Contracts;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryCatalog;

public sealed class GetRecipeCategoryCatalogEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<GetRecipeCategoryCatalogResponse>(RecipeCategoriesGroup.Route, Handle)
                 .WithName("GetRecipeCategoryCatalog")
                 .WithDescription("Gets the paged recipe-category catalog")
                 .WithTags(RecipeCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<Results<Ok<GetRecipeCategoryCatalogResponse>, ValidationProblem, ProblemHttpResult>> Handle(
        [FromQuery] string status,
        [FromQuery] string? name,
        [AsParameters] RequestParametersDto parameters,
        [FromServices] GetRecipeCategoryCatalogQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        Result<GetRecipeCategoryCatalogResponse> result = await queryHandler.Handle(
            new GetRecipeCategoryCatalogQuery(status, name, parameters),
            cancellationToken);
        return result.ToHttpResult(response => TypedResults.Ok(response));
    }
}
