using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed record RecipeCategoryCatalogItemViewModel(
    Guid Id,
    string Name,
    string TypeName,
    bool IsActive)
{
    public static RecipeCategoryCatalogItemViewModel FromApiResponse(
        RecipeCategoryCatalogItemResponse response,
        IReadOnlyDictionary<string, string> typeNames)
    {
        return new(
            response.Id,
            response.Name,
            typeNames.GetValueOrDefault(response.Type, response.Type),
            string.Equals(response.Status, "Active", StringComparison.OrdinalIgnoreCase));
    }
}
