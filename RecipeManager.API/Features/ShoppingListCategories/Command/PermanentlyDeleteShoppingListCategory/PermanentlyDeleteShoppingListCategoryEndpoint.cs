using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.PermanentlyDeleteShoppingListCategory;

public sealed class PermanentlyDeleteShoppingListCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardDelete<PermanentlyDeleteShoppingListCategoryCommand>(
                     ShoppingListCategoriesGroup.PermanentlyDeleteRoute,
                     Handle)
                 .WithName("PermanentlyDeleteShoppingListCategory")
                 .WithDescription("Permanently deletes an unassigned inactive shopping-list category")
                 .WithTags(ShoppingListCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        [FromServices] PermanentlyDeleteShoppingListCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<ShoppingListCategoryId> result = await commandHandler.Handle(
            new PermanentlyDeleteShoppingListCategoryCommand(categoryId),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
