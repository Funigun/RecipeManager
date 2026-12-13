using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Features.RecipeCategories;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.RecipeCategories.Query.GetRecipeCategoryTypes;

public sealed class GetRecipeCategoryTypesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<RecipeCategoryTypeOptionDto[]>(RecipeCategoriesGroup.TypesRoute, Handle)
                 .WithName("GetRecipeCategoryTypes")
                 .WithDescription("Gets supported recipe-category types")
                 .WithTags(RecipeCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<Results<Ok<RecipeCategoryTypeOptionDto[]>, ValidationProblem, ProblemHttpResult>> Handle(
        [FromServices] GetRecipeCategoryTypesQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        Result<RecipeCategoryTypeOptionDto[]> result = await queryHandler.Handle(
            new GetRecipeCategoryTypesQuery(),
            cancellationToken);
        return result.ToHttpResult(response => TypedResults.Ok(response));
    }
}
