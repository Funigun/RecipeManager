using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RecipeManager.Api.Features.MealCategories;
using RecipeManager.Api.Shared.Endpoint;

namespace RecipeManager.Api.Features.MealCategories.Query.GetMealCategoriesForDropdown;

public sealed class GetMealCategoriesForDropdownEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStandardGet<MealCategoryOptionDto[]>(MealCategoriesGroup.DropdownRoute, Handle)
                 .WithName("GetMealCategoriesForDropdown")
                 .WithDescription("Gets active meal categories for selection")
                 .WithTags(MealCategoriesGroup.Tag)
                 .RequireAuthorization("RecipeManagerPolicy")
                 .ProducesProblem(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Ok<MealCategoryOptionDto[]>> Handle(
        [FromServices] GetMealCategoriesForDropdownQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        MealCategoryOptionDto[] response = await queryHandler.Handle(cancellationToken);
        return TypedResults.Ok(response);
    }
}
