using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;

namespace RecipeManager.Api.Features.ShoppingListCategories;

internal static class ShoppingListCategoryPersistence
{
    public static async Task AddAndReindexAsync(
        IAppDbContext dbContext,
        IReadOnlyList<ShoppingListCategory> existingCategories,
        ShoppingListCategory newCategory,
        IReadOnlyList<ShoppingListCategory> orderedCategories,
        CancellationToken cancellationToken)
    {
        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
            await dbContext.BeginTransaction(cancellationToken);

        int nextPosition = GetNextTemporaryPosition(existingCategories);
        SetTemporaryPositions(existingCategories, nextPosition);
        await dbContext.SaveChangesAsync(cancellationToken);

        newCategory.MoveToPosition(checked(nextPosition + existingCategories.Count));
        dbContext.ShoppingListCategories.Add(newCategory);
        await dbContext.SaveChangesAsync(cancellationToken);

        SetFinalPositions(orderedCategories);
        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.CommitTransaction(cancellationToken);
    }

    public static async Task ReindexAsync(
        IAppDbContext dbContext,
        IReadOnlyList<ShoppingListCategory> orderedCategories,
        CancellationToken cancellationToken)
    {
        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
            await dbContext.BeginTransaction(cancellationToken);

        int nextPosition = GetNextTemporaryPosition(orderedCategories);
        SetTemporaryPositions(orderedCategories, nextPosition);
        await dbContext.SaveChangesAsync(cancellationToken);

        SetFinalPositions(orderedCategories);
        await dbContext.SaveChangesAsync(cancellationToken);
        await dbContext.CommitTransaction(cancellationToken);
    }

    private static int GetNextTemporaryPosition(IReadOnlyList<ShoppingListCategory> categories)
    {
        int maximumPosition = categories.Select(category => category.Position).DefaultIfEmpty(-1).Max();
        return checked(maximumPosition + 1);
    }

    private static void SetTemporaryPositions(IReadOnlyList<ShoppingListCategory> categories, int firstPosition)
    {
        for (int index = 0; index < categories.Count; index++)
        {
            categories[index].MoveToPosition(checked(firstPosition + index));
        }
    }

    private static void SetFinalPositions(IReadOnlyList<ShoppingListCategory> categories)
    {
        for (int index = 0; index < categories.Count; index++)
        {
            categories[index].MoveToPosition(index);
        }
    }
}
