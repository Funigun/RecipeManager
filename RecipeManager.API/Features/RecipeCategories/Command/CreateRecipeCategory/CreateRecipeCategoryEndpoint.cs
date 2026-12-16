using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.RecipeCategories.Command.CreateRecipeCategory;

public sealed class CreateRecipeCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPost<CreateRecipeCategoryRequest, Created>(RecipeCategoriesGroup.Route, Handle)
                 .WithName("CreateRecipeCategory")
                 .WithDescription("Creates a global recipe category")
                 .WithTags(RecipeCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<Results<Created, ValidationProblem, ProblemHttpResult>> Handle(
        CreateRecipeCategoryRequest request,
        [FromServices] CreateRecipeCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<bool> result = await commandHandler.Handle(
            new CreateRecipeCategoryCommand(request),
            cancellationToken);
        return result.ToHttpResult(_ => TypedResults.Created());
    }
}
