using FluentValidation;
using FluentValidation.Results;

namespace RecipeManager.UI.Features.Shared.Validation;

public abstract class BaseValidator<TModel> : AbstractValidator<TModel>
{
    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => ValidateValueAsync;

    private async Task<IEnumerable<string>> ValidateValueAsync(object model, string propertyName)
    {
        if (model is not TModel typedModel)
        {
            throw new ArgumentException($"Expected a model of type {typeof(TModel).Name}.", nameof(model));
        }

        ValidationResult result = await ValidateAsync(
            ValidationContext<TModel>.CreateWithOptions(
                typedModel,
                options => options.IncludeProperties(propertyName)));

        return result.IsValid
            ? []
            : result.Errors.Select(error => error.ErrorMessage);
    }
}
