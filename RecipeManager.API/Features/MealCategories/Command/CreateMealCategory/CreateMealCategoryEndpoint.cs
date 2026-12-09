using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.MealCategories.Command.CreateMealCategory;

public sealed class CreateMealCategoryEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardPost<CreateMealCategoryRequest, MealCategoryDto>(MealCategoriesGroup.Route, Handle)
                 .WithName("CreateMealCategory")
                 .WithDescription("Creates a meal category")
                 .WithTags(MealCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<Results<Created<MealCategoryDto>, ValidationProblem, ProblemHttpResult>> Handle(
        CreateMealCategoryRequest request,
        [FromServices] CreateMealCategoryCommandHandler commandHandler,
        CancellationToken cancellationToken)
    {
        Result<MealCategoryDto> result = await commandHandler.Handle(
            new CreateMealCategoryCommand(request),
            cancellationToken);

        return result.ToHttpResult(response =>
            TypedResults.Created(MealCategoriesGroup.MealCategoryById(response.Id), response));
    }
}
