using RecipeManager.Api.Domain.Common.Abstractions;
using RecipeManager.Api.Shared.Contracts.Exceptions;

namespace RecipeManager.Api.Domain.Dishes;

public sealed class DishDomainValidator : IDomainModelValidator<Dish>
{
    public const int NameMaxLength = 250;

    public const int ImageUrlMaxLength = 2000;

    public void Validate(Dish entity)
    {
        if (string.IsNullOrWhiteSpace(entity.OwnerId))
        {
            throw new DomainValidationException("A dish requires an owner.");
        }

        if (string.IsNullOrWhiteSpace(entity.Name) || entity.Name.Length > NameMaxLength)
        {
            throw new DomainValidationException("Dish name is required and must not exceed 250 characters.");
        }

        if (!Uri.TryCreate(entity.ImageUrl, UriKind.Absolute, out Uri? imageUri) ||
            (imageUri.Scheme != Uri.UriSchemeHttp && imageUri.Scheme != Uri.UriSchemeHttps) ||
            entity.ImageUrl.Length > ImageUrlMaxLength)
        {
            throw new DomainValidationException("Dish image must be a valid HTTP or HTTPS URL of at most 2,000 characters.");
        }

        if (entity.Recipes.Count == 0 && entity.Nutrition is null)
        {
            throw new DomainValidationException("A standalone dish requires nutrition.");
        }

        if (entity.Nutrition is not null && (
            entity.Nutrition.Calories < 0 ||
            entity.Nutrition.Carbohydrates < 0 ||
            entity.Nutrition.Fats < 0 ||
            entity.Nutrition.Proteins < 0))
        {
            throw new DomainValidationException("Dish nutrition values cannot be negative.");
        }
    }
}
