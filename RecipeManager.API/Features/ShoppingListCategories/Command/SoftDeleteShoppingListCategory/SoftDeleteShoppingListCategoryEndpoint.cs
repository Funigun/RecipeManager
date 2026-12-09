using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.SoftDeleteShoppingListCategory;

public sealed class SoftDeleteShoppingListCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardDelete<SoftDeleteShoppingListCategoryCommand>(
                     ShoppingListCategoriesGroup.CategoryRoute,
                     Handle)
                 .WithName("SoftDeleteShoppingListCategory")
                 .WithDescription("Marks a shopping-list category inactive without changing ingredient assignments")
                 .WithTags(ShoppingListCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> Handle(
        Guid categoryId,
        [FromServices] SoftDeleteShoppingListCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<ShoppingListCategoryId> result = await commandHandler.Handle(
            new SoftDeleteShoppingListCategoryCommand(categoryId),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.NoContent());
    }
}
