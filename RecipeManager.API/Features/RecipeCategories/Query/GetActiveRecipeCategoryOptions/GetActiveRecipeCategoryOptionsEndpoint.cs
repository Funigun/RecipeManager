using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Features.RecipeCategories;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.RecipeCategories.Query.GetActiveRecipeCategoryOptions;

public sealed class GetActiveRecipeCategoryOptionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<RecipeCategoryOptionDto[]>(RecipeCategoriesGroup.OptionsRoute, Handle)
                 .WithName("GetActiveRecipeCategoryOptions")
                 .WithDescription("Gets active recipe-category options")
                 .WithTags(RecipeCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Ok<RecipeCategoryOptionDto[]>> Handle(
        [FromServices] GetActiveRecipeCategoryOptionsQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        RecipeCategoryOptionDto[] response = await queryHandler.Handle(cancellationToken);
        return TypedResults.Ok(response);
    }
}
