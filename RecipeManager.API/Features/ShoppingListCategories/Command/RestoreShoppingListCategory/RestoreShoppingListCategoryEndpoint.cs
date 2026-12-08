using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.RestoreShoppingListCategory;

public sealed class RestoreShoppingListCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPostWithoutBody<RestoreShoppingListCategoryCommand>(
                     ShoppingListCategoriesGroup.RestoreRoute,
                     Handle)
                 .WithName("RestoreShoppingListCategory")
                 .WithDescription("Restores an inactive shopping-list category")
                 .WithTags(ShoppingListCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        [FromServices] RestoreShoppingListCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<ShoppingListCategoryId> result = await commandHandler.Handle(
            new RestoreShoppingListCategoryCommand(categoryId),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
