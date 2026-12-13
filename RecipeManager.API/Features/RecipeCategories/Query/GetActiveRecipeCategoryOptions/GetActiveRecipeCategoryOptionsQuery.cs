using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes.Enums;

namespace RecipeManager.Api.Features.RecipeCategories.Query.GetActiveRecipeCategoryOptions;

public sealed record RecipeCategoryOptionDto(Guid Id, string Name, string Type);

public sealed class GetActiveRecipeCategoryOptionsQueryHandler(IAppDbContext dbContext)
{
    public Task<RecipeCategoryOptionDto[]> Handle(CancellationToken cancellationToken)
    {
        return GetOptionsAsync(dbContext, cancellationToken);
    }

    private static async Task<RecipeCategoryOptionDto[]> GetOptionsAsync(
        IAppDbContext dbContext,
        CancellationToken cancellationToken)
    {
        List<RecipeCategoryOptionProjection> rows = await dbContext.RecipeCategories
            .AsNoTracking()
            .Where(category => category.Status == RecipeCategoryStatus.Active)
            .OrderBy(category => category.Name)
            .Select(category => new RecipeCategoryOptionProjection(
                category.Id.Value,
                category.Name,
                category.Type))
            .ToListAsync(cancellationToken);

        return rows
            .Select(row => new RecipeCategoryOptionDto(row.Id, row.Name, row.Type.ToString()))
            .ToArray();
    }

    private sealed record RecipeCategoryOptionProjection(Guid Id, string Name, RecipeCategoryType Type);
}
