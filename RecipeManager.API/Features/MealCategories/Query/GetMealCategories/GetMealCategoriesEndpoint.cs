using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Application;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Presentation;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.MealCategories.Query.GetMealCategories;

public sealed class GetMealCategoriesEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<GetMealCategoriesCollectionResponse>(MealCategoriesGroup.Route, Handle)
                 .WithName("GetMealCategories")
                 .WithDescription("Gets the meal-category catalog")
                 .WithTags(MealCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status400BadRequest)
                 .ProducesProblem(StatusCodes.Status401Unauthorized)
                 .ProducesProblem(StatusCodes.Status403Forbidden);
    }

    private static async Task<Results<Ok<GetMealCategoriesCollectionResponse>, ValidationProblem, ProblemHttpResult>> Handle(
        [FromQuery] string? name,
        [FromQuery] string? sortDirection,
        [FromServices] GetMealCategoriesQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        Result<GetMealCategoriesCollectionResponse> result = await queryHandler.Handle(
            new GetMealCategoriesQuery(name, sortDirection ?? "asc"),
            cancellationToken);
        return result.ToHttpResult(response => TypedResults.Ok(response));
    }
}
