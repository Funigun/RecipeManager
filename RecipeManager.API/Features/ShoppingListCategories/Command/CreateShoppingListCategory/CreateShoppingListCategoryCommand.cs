using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Ingredients;
using RecipeManager.Api.Features.Validation;
using RecipeManager.Api.Shared.Contracts.Authorization;

namespace RecipeManager.Api.Features.ShoppingListCategories.Command.CreateShoppingListCategory;

public sealed record CreateShoppingListCategoryRequest(string Name);

public sealed record CreateShoppingListCategoryCommand(CreateShoppingListCategoryRequest Request);

public sealed record CreateShoppingListCategoryResponse(
    Guid Id,
    string Name,
    int Position,
    string Status,
    ShoppingListCategoryItemActionDto Actions)
{
    internal static CreateShoppingListCategoryResponse FromCategory(ShoppingListCategory category)
    {
        return new CreateShoppingListCategoryResponse(
            category.Id.Value,
            category.Name,
            category.Position,
            category.Status.ToString(),
            new ShoppingListCategoryItemActionDto(
                CanReorder: true,
                CanSoftDelete: true,
                CanRestore: false,
                CanPermanentlyDelete: false));
    }
}

public sealed class CreateShoppingListCategoryCommandHandler(
    IAppDbContext dbContext,
    IAuthorizationPolicy<CreateShoppingListCategoryRequest> authorizationPolicy,
    IValidator<CreateShoppingListCategoryRequest> validator)
{
    public async Task<Result<CreateShoppingListCategoryResponse>> Handle(
        CreateShoppingListCategoryCommand command,
        CancellationToken cancellationToken)
    {
        CreateShoppingListCategoryRequest request = command.Request;
        if (!await authorizationPolicy.IsAuthorized(request))
        {
            return new AuthorizationError();
        }

        ValidationResult validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BaseValidator<CreateShoppingListCategoryRequest>.ToValidationError(validationResult);
        }

        List<ShoppingListCategory> existingCategories = await dbContext.ShoppingListCategories
            .OrderBy(category => category.Position)
            .ToListAsync(cancellationToken);
        ShoppingListCategory category = ShoppingListCategoryCatalog.CreateActive(existingCategories, request.Name);
        List<ShoppingListCategory> orderedCategories = existingCategories
            .Append(category)
            .OrderBy(item => item.Position)
            .ToList();

        await ShoppingListCategoryPersistence.AddAndReindexAsync(
            dbContext,
            existingCategories,
            category,
            orderedCategories,
            cancellationToken);

        return CreateShoppingListCategoryResponse.FromCategory(category);
    }
}
