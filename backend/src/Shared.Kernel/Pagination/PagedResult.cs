namespace Shared.Kernel.Pagination;

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount)
{
    public int TotalPages 
        => PageSize <= 0 
            ? 0 
            : (TotalCount + PageSize - 1) / PageSize;
    
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}