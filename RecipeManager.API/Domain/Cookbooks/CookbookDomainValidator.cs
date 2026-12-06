using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Cookbooks;

public sealed class CookbookDomainValidator : IDomainModelValidator<Cookbook>
{
    public const int CookbookTitleMaxLength = 100;

    public const int CookbookDescriptionMaxLength = 1000;

    public void Validate(Cookbook entity)
    {
        if (string.IsNullOrWhiteSpace(entity.OwnerId))
        {
            throw new DomainValidationException("A cookbook requires an owner.");
        }

        if (string.IsNullOrWhiteSpace(entity.Title) || entity.Title.Length > CookbookTitleMaxLength)
        {
            throw new DomainValidationException("Cookbook title is required and must not exceed 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(entity.Description) || entity.Description.Length > CookbookDescriptionMaxLength)
        {
            throw new DomainValidationException("Cookbook description is required and must not exceed 1,000 characters.");
        }
    }
}
