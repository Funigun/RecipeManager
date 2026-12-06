using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Cookbooks;

public sealed class CookbookCategoryDomainValidator : IDomainModelValidator<CookbookCategory>
{
    public const int CookbookCategoryNameMaxLength = 100;

    public void Validate(CookbookCategory entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > CookbookCategoryNameMaxLength)
        {
            throw new DomainValidationException("Cookbook category name is required and must not exceed 100 characters.");
        }

        if (entity.Cookbook is null)
        {
            throw new DomainValidationException("A cookbook category requires a cookbook.");
        }

        HashSet<CookbookCategory> ancestors = [entity];
        int depth = 1;
        for (CookbookCategory? parent = entity.Parent; parent is not null; parent = parent.Parent)
        {
            if (!ancestors.Add(parent))
            {
                throw new DomainValidationException("Cookbook category nesting cannot contain a cycle.");
            }

            if (!ReferenceEquals(parent.Cookbook, entity.Cookbook) &&
                (parent.Cookbook is null ||
                 entity.Cookbook.Id.Value == Guid.Empty ||
                 parent.Cookbook.Id != entity.Cookbook.Id))
            {
                throw new DomainValidationException("A cookbook category and its parent must belong to the same cookbook.");
            }

            depth++;
        }

        if (depth > 5)
        {
            throw new DomainValidationException("Cookbook category nesting cannot exceed five levels.");
        }
    }
}
