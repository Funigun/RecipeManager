using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Features.ShoppingListCategories.Query.GetShoppingListCategoriesOptions;

public sealed record ShoppingListCategoryOptionDto(Guid Id, string Name, int Position, string Status);

public sealed class GetShoppingListCategoriesOptionsQueryHandler(IAppDbContext dbContext)
{
    public async Task<ShoppingListCategoryOptionDto[]> Handle(CancellationToken cancellationToken)
    {
        List<ShoppingListCategoryOptionProjection> rows = await dbContext.ShoppingListCategories
            .AsNoTracking()
            .OrderBy(category => category.Position)
            .Select(category => new ShoppingListCategoryOptionProjection(
                category.Id.Value,
                category.Name,
                category.Position,
                category.Status))
            .ToListAsync(cancellationToken);

        return rows
            .Select(category => new ShoppingListCategoryOptionDto(
                category.Id,
                category.Name,
                category.Position,
                category.Status.ToString()))
            .ToArray();
    }

    private sealed record ShoppingListCategoryOptionProjection(
        Guid Id,
        string Name,
        int Position,
        ShoppingListCategoryStatus Status);
}
