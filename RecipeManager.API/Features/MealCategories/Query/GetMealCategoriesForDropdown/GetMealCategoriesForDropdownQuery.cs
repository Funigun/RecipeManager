using Microsoft.EntityFrameworkCore;
using RecipeManager.Api.Application.Abstractions;
using RecipeManager.Api.Domain.MealPlan;
using RecipeManager.Api.Features.MealCategories;

namespace RecipeManager.Api.Features.MealCategories.Query.GetMealCategoriesForDropdown;

public sealed class GetMealCategoriesForDropdownQueryHandler(IAppDbContext dbContext)
{
    public Task<MealCategoryOptionDto[]> Handle(CancellationToken cancellationToken)
    {
        return dbContext.MealCategories
            .AsNoTracking()
            .Where(category => category.Status == MealCategoryStatus.Active)
            .OrderBy(category => category.Name)
            .Select(category => new MealCategoryOptionDto(category.Id.Value, category.Name))
            .ToArrayAsync(cancellationToken);
    }
}
