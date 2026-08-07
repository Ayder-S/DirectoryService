namespace DS.Contracts.Departments.Get;

public record DepartmentListItemDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Path { get; init; } = null!;
    public short Depth { get; init; } 
    public DateTime CreatedAt { get; init; }
}