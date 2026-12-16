using RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Shared;

namespace RecipeManager.UI.Features.Recipes.Categories.ListRecipeCategoryCatalog.Models;

public sealed record RecipeCategoryCatalogItemViewModel(
    Guid Id,
    string Name,
    string TypeId,
    string TypeName,
    bool IsActive,
    bool CanEdit,
    bool CanSoftDelete,
    bool CanRestore,
    bool CanPermanentlyDelete)
{
    public static RecipeCategoryCatalogItemViewModel FromApiResponse(
        RecipeCategoryCatalogItemResponse response,
        IReadOnlyList<RecipeCategoryTypeOptionViewModel> typeOptions)
    {
        string typeName = typeOptions.FirstOrDefault(option =>
            option.Id.Equals(response.Type, StringComparison.OrdinalIgnoreCase))?.Name ?? response.Type;

        return new(
            response.Id,
            response.Name,
            response.Type,
            typeName,
            string.Equals(response.Status, "Active", StringComparison.OrdinalIgnoreCase),
            response.Actions.CanEdit,
            response.Actions.CanSoftDelete,
            response.Actions.CanRestore,
            response.Actions.CanPermanentlyDelete);
    }
}
