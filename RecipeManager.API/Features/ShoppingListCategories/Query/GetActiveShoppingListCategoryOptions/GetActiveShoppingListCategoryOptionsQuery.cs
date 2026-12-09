using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Features.ShoppingListCategories.Query.GetActiveShoppingListCategoryOptions;

public sealed record ShoppingListCategoryOptionDto(Guid Id, string Name, int Position);

public sealed class GetActiveShoppingListCategoryOptionsQueryHandler(IAppDbContext dbContext)
{
    public async Task<IReadOnlyList<ShoppingListCategoryOptionDto>> Handle(CancellationToken cancellationToken)
    {
        return await dbContext.ShoppingListCategories.AsNoTracking()
            .Where(category => category.Status == ShoppingListCategoryStatus.Active)
            .OrderBy(category => category.Position)
            .Select(category => new ShoppingListCategoryOptionDto(
                category.Id.Value,
                category.Name,
                category.Position))
            .ToListAsync(cancellationToken);
    }
}
