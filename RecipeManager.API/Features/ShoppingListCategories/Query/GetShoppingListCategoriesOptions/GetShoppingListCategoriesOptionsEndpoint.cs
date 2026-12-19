using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategoriesOptions;

public sealed class GetShoppingListCategoriesOptionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<ShoppingListCategoryOptionDto[]>(ShoppingListCategoriesGroup.AllOptionsRoute, Handle)
                 .WithName("GetShoppingListCategoriesOptions")
                 .WithDescription("Gets shopping-list categories for filtering")
                 .WithTags(ShoppingListCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Ok<ShoppingListCategoryOptionDto[]>> Handle(
        [FromServices] GetShoppingListCategoriesOptionsQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        ShoppingListCategoryOptionDto[] options = await queryHandler.Handle(cancellationToken);
        return TypedResults.Ok(options);
    }
}
