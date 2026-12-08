using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.Units;
using RecipeManager.Api.Domain.Units.Enums;

namespace RecipeManager.Api.Features.Validation;

internal static class UnitValidationExtensions
{
    public static IRuleBuilderOptions<T, string> MustHaveUniqueUnitName<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IAppDbContext dbContext,
        string message)
    {
        return ruleBuilder.MustAsync(async (name, cancellationToken) =>
            !await dbContext.Units.AnyAsync(unit => unit.Name == name, cancellationToken))
            .WithMessage(message);
    }

    public static IRuleBuilderOptions<T, string> MustHaveUniqueUnitName<T>(
        this IRuleBuilder<T, string> ruleBuilder,
        IAppDbContext dbContext,
        Func<UnitId> excludedIdSelector,
        string message)
    {
        return ruleBuilder.MustAsync(async (name, cancellationToken) =>
        {
            UnitId excludedId = excludedIdSelector();
            return !await dbContext.Units.AnyAsync(unit => unit.Name == name && unit.Id != excludedId, cancellationToken);
        }).WithMessage(message);
    }

    public static IRuleBuilderOptions<T, string?> MustHaveUniqueUnitShortName<T>(
        this IRuleBuilder<T, string?> ruleBuilder,
        IAppDbContext dbContext,
        string message)
    {
        return ruleBuilder.MustAsync(async (shortName, cancellationToken) =>
            shortName is null || !await dbContext.Units.AnyAsync(unit => unit.ShortName == shortName, cancellationToken))
            .WithMessage(message);
    }

    public static IRuleBuilderOptions<T, string?> MustHaveUniqueUnitShortName<T>(
        this IRuleBuilder<T, string?> ruleBuilder,
        IAppDbContext dbContext,
        Func<UnitId> excludedIdSelector,
        string message)
    {
        return ruleBuilder.MustAsync(async (shortName, cancellationToken) =>
        {
            if (shortName is null)
            {
                return true;
            }

            UnitId excludedId = excludedIdSelector();
            return !await dbContext.Units.AnyAsync(unit => unit.ShortName == shortName && unit.Id != excludedId, cancellationToken);
        }).WithMessage(message);
    }

    public static IRuleBuilderOptions<T, string> ValidateUnitName<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(name =>
                !string.IsNullOrWhiteSpace(name)
                && name.Length <= UnitDomainValidator.UnitNameMaxLength)
            .WithMessage(UnitDomainValidator.UnitNameValidationMessage);
    }

    public static IRuleBuilderOptions<T, string?> ValidateUnitShortName<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.Must(shortName =>
                shortName is null
                || (!string.IsNullOrWhiteSpace(shortName)
                    && shortName.Length <= UnitDomainValidator.UnitShortNameMaxLength))
            .WithMessage(UnitDomainValidator.UnitShortNameValidationMessage);
    }

    public static IRuleBuilderOptions<T, string> ValidateUnitPluralName<T>(
        this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.Must(pluralName =>
                !string.IsNullOrWhiteSpace(pluralName)
                && pluralName.Length <= UnitDomainValidator.UnitPluralNameMaxLength)
            .WithMessage(UnitDomainValidator.UnitPluralNameValidationMessage);
    }

    public static IRuleBuilderOptions<T, string?> ValidateUnitPluralShortName<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.Must(pluralShortName =>
                pluralShortName is null || pluralShortName.Length <= UnitDomainValidator.UnitPluralShortNameMaxLength)
            .WithMessage(UnitDomainValidator.UnitPluralShortNameValidationMessage);
    }

    public static IRuleBuilderOptions<T, bool> MustBeOnlyReferenceUnitInGroup<T>(
        this IRuleBuilder<T, bool> ruleBuilder,
        IAppDbContext dbContext,
        Func<T, UnitGroup> groupSelector,
        Func<T, UnitId?> excludedIdSelector,
        string message)
    {
        return ruleBuilder.MustAsync(async (request, isReferenceUnit, cancellationToken) =>
        {
            if (!isReferenceUnit)
            {
                return true;
            }

            UnitId? excludedId = excludedIdSelector(request);
            return !await dbContext.Units.AnyAsync(
                unit => unit.Group == groupSelector(request)
                    && unit.IsReferenceUnit
                    && (excludedId == null || unit.Id != excludedId),
                cancellationToken);
        }).WithMessage(message);
    }

    public static IRuleBuilderOptions<T, decimal> ValidateUnitConversionFactor<T>(
        this IRuleBuilder<T, decimal> ruleBuilder,
        Func<T, bool> isReferenceUnitSelector)
    {
        return ruleBuilder.Must((request, conversionFactor) =>
                conversionFactor > 0
                && decimal.Round(conversionFactor, 2) == conversionFactor
                && (!isReferenceUnitSelector(request) || conversionFactor == 1m))
            .WithMessage(UnitDomainValidator.UnitConversionFactorValidationMessage);
    }

    public static IRuleBuilderOptions<T, Guid> MustNotBeCurrentGroupReference<T>(
        this IRuleBuilder<T, Guid> ruleBuilder,
        IAppDbContext dbContext,
        string message)
    {
        return ruleBuilder.MustAsync(async (id, cancellationToken) =>
                !await dbContext.Units.AnyAsync(
                    unit => unit.Id == new UnitId(id) && unit.IsReferenceUnit,
                    cancellationToken))
            .WithMessage(message);
    }

    public static IRuleBuilderOptions<T, Guid> MustNotBeReferencedByIngredientsOrRecipes<T>(
        this IRuleBuilder<T, Guid> ruleBuilder,
        IAppDbContext dbContext,
        string message)
    {
        return ruleBuilder.MustAsync(async (id, cancellationToken) =>
        {
            UnitId unitId = new(id);
            bool usedByGlobalIngredient = await dbContext.GlobalIngredients.AnyAsync(
                ingredient => ingredient.PrimaryUnit.Id == unitId,
                cancellationToken);
            if (usedByGlobalIngredient)
            {
                return false;
            }

            bool usedByPrivateIngredient = await dbContext.PrivateIngredients.AnyAsync(
                ingredient => ingredient.PrimaryUnit.Id == unitId,
                cancellationToken);
            if (usedByPrivateIngredient)
            {
                return false;
            }

            bool usedAsGlobalConversion = await dbContext.GlobalIngredients.AnyAsync(
                ingredient => ingredient.Conversions.Any(conversion => conversion.AlternateUnit.Id == unitId),
                cancellationToken);
            if (usedAsGlobalConversion)
            {
                return false;
            }

            return !await dbContext.Recipes.AnyAsync(
                recipe => recipe.Ingredients.Any(ingredient => ingredient.Unit.Id == unitId)
                    || recipe.OutputAmount.Unit.Id == unitId
                    || recipe.Nutrition.BasisUnit.Id == unitId,
                cancellationToken);
        }).WithMessage(message);
    }
}
