using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.ShoppingListCategories.Query.GetActiveShoppingListCategoryOptions;

public sealed class GetActiveShoppingListCategoryOptionsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<IReadOnlyList<ShoppingListCategoryOptionDto>>(
                     ShoppingListCategoriesGroup.OptionsRoute,
                     Handle)
                 .WithName("GetActiveShoppingListCategoryOptions")
                 .WithDescription("Gets active shopping-list categories for ingredient assignment")
                 .WithTags(ShoppingListCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Ok<IReadOnlyList<ShoppingListCategoryOptionDto>>> Handle(
        [FromServices] GetActiveShoppingListCategoryOptionsQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ShoppingListCategoryOptionDto> options = await queryHandler.Handle(cancellationToken);
        return TypedResults.Ok(options);
    }
}
