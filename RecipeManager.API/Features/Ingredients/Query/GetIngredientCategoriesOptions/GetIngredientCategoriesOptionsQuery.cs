using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Features.Ingredients.Query.GetIngredientCategoriesOptions;

public sealed record IngredientCategoryOptionDto(Guid Id, string Name, string Status);

public sealed class GetIngredientCategoriesOptionsQueryHandler(IAppDbContext dbContext)
{
    public async Task<IngredientCategoryOptionDto[]> Handle(CancellationToken cancellationToken)
    {
        List<IngredientCategoryOptionProjection> rows = await dbContext.IngredientCategories
            .AsNoTracking()
            .OrderBy(category => category.Name)
            .Select(category => new IngredientCategoryOptionProjection(
                category.Id.Value,
                category.Name,
                category.Status))
            .ToListAsync(cancellationToken);

        return rows
            .Select(category => new IngredientCategoryOptionDto(
                category.Id,
                category.Name,
                category.Status.ToString()))
            .ToArray();
    }

    private sealed record IngredientCategoryOptionProjection(
        Guid Id,
        string Name,
        IngredientCategoryStatus Status);
}
