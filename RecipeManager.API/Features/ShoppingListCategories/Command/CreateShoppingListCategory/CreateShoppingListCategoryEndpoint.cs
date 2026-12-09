using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.CreateShoppingListCategory;

public sealed class CreateShoppingListCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPost<CreateShoppingListCategoryRequest, CreateShoppingListCategoryResponse>(
                     ShoppingListCategoriesGroup.Route,
                     Handle)
                 .WithName("CreateShoppingListCategory")
                 .WithDescription("Creates an active shopping-list category")
                 .WithTags(ShoppingListCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status403Forbidden)
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<Created<CreateShoppingListCategoryResponse>, ValidationProblem, ProblemHttpResult>> Handle(
        CreateShoppingListCategoryRequest request,
        [FromServices] CreateShoppingListCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<CreateShoppingListCategoryResponse> result = await commandHandler.Handle(
            new CreateShoppingListCategoryCommand(request),
            cancellationToken);
        return result.ToHttpResult(response =>
            TypedResults.Created(ShoppingListCategoriesGroup.CategoryById(response.Id), response));
    }
}
