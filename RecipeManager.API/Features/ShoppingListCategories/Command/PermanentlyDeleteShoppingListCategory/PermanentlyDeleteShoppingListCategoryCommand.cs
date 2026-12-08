using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.PermanentlyDeleteShoppingListCategory;

public sealed record PermanentlyDeleteShoppingListCategoryCommand(Guid CategoryId);

public sealed class PermanentlyDeleteShoppingListCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<PermanentlyDeleteShoppingListCategoryCommand> authorizationPolicy)
{
    public async Task<Result<ShoppingListCategoryId>> Handle(
        PermanentlyDeleteShoppingListCategoryCommand command,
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

        bool isAssignedToGlobalIngredient = await dbContext.GlobalIngredients.AsNoTracking()
            .AnyAsync(
                ingredient => ingredient.ShoppingListCategory != null
                    && ingredient.ShoppingListCategory.Id == categoryId,
                cancellationToken);
        bool isAssignedToPrivateIngredient = await dbContext.PrivateIngredients.AsNoTracking()
            .AnyAsync(
                ingredient => ingredient.ShoppingListCategory != null
                    && ingredient.ShoppingListCategory.Id == categoryId,
                cancellationToken);
        if (isAssignedToGlobalIngredient || isAssignedToPrivateIngredient)
        {
            return new ValidationError(new Dictionary<string, string[]>
            {
                ["CategoryId"] = ["Shopping-list category is in use by one or more ingredients."]
            });
        }

        dbContext.ShoppingListCategories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        return category.Id;
    }
}
