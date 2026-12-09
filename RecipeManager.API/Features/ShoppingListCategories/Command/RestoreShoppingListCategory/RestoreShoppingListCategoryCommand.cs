using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.RestoreShoppingListCategory;

public sealed record RestoreShoppingListCategoryCommand(Guid CategoryId);

public sealed class RestoreShoppingListCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<RestoreShoppingListCategoryCommand> authorizationPolicy)
{
    public async Task<Result<ShoppingListCategoryId>> Handle(
        RestoreShoppingListCategoryCommand command,
        CancellationToken cancellationToken)
    {
        if (!await authorizationPolicy.IsAuthorized(command))
        {
            return new AuthorizationError();
        }

        ShoppingListCategoryId categoryId = new(command.CategoryId);
        ShoppingListCategory? category = await dbContext.ShoppingListCategories
            .FirstOrDefaultAsync(item => item.Id == categoryId, cancellationToken);
        if (category is null)
        {
            return new NotFoundError();
        }

        if (category.Status != ShoppingListCategoryStatus.Inactive)
        {
            return new ValidationError(new Dictionary<string, string[]>
            {
                ["CategoryId"] = ["Shopping-list category is already active."]
            });
        }

        List<ShoppingListCategory> categories = await dbContext.ShoppingListCategories
            .ToListAsync(cancellationToken);
        ShoppingListCategoryCatalog.Restore(categories, category);
        List<ShoppingListCategory> orderedCategories = categories.OrderBy(item => item.Position).ToList();
        await ShoppingListCategoryPersistence.ReindexAsync(dbContext, orderedCategories, cancellationToken);

        return category.Id;
    }
}
