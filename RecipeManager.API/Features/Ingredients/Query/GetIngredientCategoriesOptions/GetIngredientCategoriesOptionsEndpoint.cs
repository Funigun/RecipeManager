using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategoriesOptions;

public sealed class GetIngredientCategoriesOptionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<IngredientCategoryOptionDto[]>(IngredientsGroup.OptionsRoute, Handle)
                 .WithName("GetIngredientCategoriesOptions")
                 .WithDescription("Gets ingredient categories for filtering")
                 .WithTags(IngredientsGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Ok<IngredientCategoryOptionDto[]>> Handle(
        [FromServices] GetIngredientCategoriesOptionsQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        IngredientCategoryOptionDto[] options = await queryHandler.Handle(cancellationToken);
        return TypedResults.Ok(options);
    }
}
