using RecipeManager.UI.Features.Ingredients.Models;
using RecipeManager.UI.Features.Shared.Models;
using RecipeManager.UI.Shared.Api;

namespace RecipeManager.UI.Features.Ingredients.Shared;

public sealed class GlobalIngredientsApiClient(ApiClientTransport transport)
{
    public Task<ApiResult<GlobalIngredientCatalogResponse>> GetCatalogAsync(
        GlobalIngredientCatalogFilterModel filter,
        PageState pageState,
        CancellationToken cancellationToken = default)
    {
        List<string> query = [
            $"status={Uri.EscapeDataString(filter.Status)}",
            $"sortBy={Uri.EscapeDataString(filter.SortBy)}",
            $"sortDirection={Uri.EscapeDataString(filter.SortDirection)}",
            $"page={pageState.CurrentPage}",
            $"pageSize={pageState.PageSize}"
        ];

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            query.Add($"name={Uri.EscapeDataString(filter.Name.Trim())}");
        }

        query.AddRange(filter.ShoppingListCategoryIds.Select(
            id => $"shoppingListCategoryIds={Uri.EscapeDataString(id.ToString("D"))}"));
        query.AddRange(filter.ClassificationCategoryIds.Select(
            id => $"classificationCategoryIds={Uri.EscapeDataString(id.ToString("D"))}"));

        HttpRequestMessage request = new(
            HttpMethod.Get,
            $"api/global-ingredients?{string.Join("&", query)}");
        return transport.SendAsync<GlobalIngredientCatalogResponse>(request, cancellationToken);
    }
}
