using RecipeManager.Api.Domain.Common.Abstractions;

namespace RecipeManager.Api.Domain.Cookbooks;

public sealed class Cookbook : AuditableEntity, IEntity<CookbookId>
{
    private List<CookbookCategory> _categories = [];

    public CookbookId Id { get; set; }

    public string OwnerId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? CoverImageUrl { get; set; }

    public IReadOnlyList<CookbookCategory> Categories => _categories;

    private Cookbook()
    {
    }

    public static Cookbook Create(string ownerId, string title, string description, string? coverImageUrl, IEnumerable<CookbookCategory> categories)
    {
        return new()
        {
            OwnerId = ownerId,
            Title = title,
            Description = description,
            CoverImageUrl = coverImageUrl,
            _categories = categories.ToList()
        };
    }

    public void Update(string title, string description, string? coverImageUrl, IEnumerable<CookbookCategory> categories)
    {
        Title = title;
        Description = description;
        CoverImageUrl = coverImageUrl;
        _categories = categories.ToList();
    }
}
