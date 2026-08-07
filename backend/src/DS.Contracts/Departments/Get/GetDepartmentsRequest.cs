namespace DS.Contracts.Departments.Get;

public record GetDepartmentsRequest 
{
    public string? Search { get; init; } 
    public string? SortBy { get; init; }
    public string? SortDir { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}