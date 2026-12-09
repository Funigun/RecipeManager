using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.ReorderShoppingListCategories;

public sealed class ReorderShoppingListCategoriesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPut<ReorderShoppingListCategoriesRequest, IReadOnlyList<ReorderShoppingListCategoryResponse>>(
                     ShoppingListCategoriesGroup.ReorderRoute,
                     Handle)
                 .WithName("ReorderShoppingListCategories")
                 .WithDescription("Moves an active shopping-list category to a new default position")
                 .WithTags(ShoppingListCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<Ok<IReadOnlyList<ReorderShoppingListCategoryResponse>>, ValidationProblem, ProblemHttpResult>> Handle(
        ReorderShoppingListCategoriesRequest request,
        [FromServices] ReorderShoppingListCategoriesCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<ReorderShoppingListCategoryResponse>> result = await commandHandler.Handle(
            new ReorderShoppingListCategoriesCommand(request),
            cancellationToken);
        return result.ToHttpResult(response => TypedResults.Ok(response));
    }
}
