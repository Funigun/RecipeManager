using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.SoftDeleteShoppingListCategory;

public sealed record SoftDeleteShoppingListCategoryCommand(Guid CategoryId);

public sealed class SoftDeleteShoppingListCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<SoftDeleteShoppingListCategoryCommand> authorizationPolicy)
{
    public async Task<Result<ShoppingListCategoryId>> Handle(
        SoftDeleteShoppingListCategoryCommand command,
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

        if (category.Status != ShoppingListCategoryStatus.Active)
        {
            return new ValidationError(new Dictionary<string, string[]>
            {
                ["CategoryId"] = ["Shopping-list category is already inactive."]
            });
        }

        List<ShoppingListCategory> categories = await dbContext.ShoppingListCategories
            .ToListAsync(cancellationToken);
        ShoppingListCategoryCatalog.SoftDelete(categories, category);
        List<ShoppingListCategory> orderedCategories = categories.OrderBy(item => item.Position).ToList();
        await ShoppingListCategoryPersistence.ReindexAsync(dbContext, orderedCategories, cancellationToken);

        return category.Id;
    }
}
