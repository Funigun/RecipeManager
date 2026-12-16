using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Recipes;
using RecipeManager.Api.Domain.Recipes.Enums;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.RecipeCategories.Command.RestoreRecipeCategory;

public sealed record RestoreRecipeCategoryRequest(Guid CategoryId);

public sealed record RestoreRecipeCategoryCommand(RestoreRecipeCategoryRequest Request);

public sealed class RestoreRecipeCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<RestoreRecipeCategoryRequest> authorizationPolicy)
{
    public async Task<Result<RecipeCategoryId>> Handle(
        RestoreRecipeCategoryCommand command,
        CancellationToken cancellationToken)
    {
        RestoreRecipeCategoryRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        RecipeCategoryId id = new(request.CategoryId);
        RecipeCategory? category = await dbContext.RecipeCategories
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (category is null)
        {
            return new NotFoundError();
        }

        if (category.Status != RecipeCategoryStatus.Inactive)
        {
            return new ValidationError(new Dictionary<string, string[]>
            {
                ["CategoryId"] = ["Only inactive recipe categories can be restored."]
            });
        }

        category.Restore();
        await dbContext.SaveChangesAsync(cancellationToken);
        return id;
    }
}
