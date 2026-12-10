namespace RecipeManager.UI.Features.Shared.Models;

public sealed record PageState
{
    public PageState(int currentPage, int pageSize, int totalCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(currentPage, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);

        CurrentPage = currentPage;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public int CurrentPage { get; }

    public int PageSize { get; }

    public int TotalCount { get; }

    public int TotalPages => TotalCount == 0
        ? 0
        : (int)(((long)TotalCount + PageSize - 1) / PageSize);

    public PageState WithCurrentPage(int currentPage)
    {
        return new PageState(currentPage, PageSize, TotalCount);
    }

    public PageState WithPageSize(int pageSize)
    {
        return new PageState(1, pageSize, TotalCount);
    }
}
