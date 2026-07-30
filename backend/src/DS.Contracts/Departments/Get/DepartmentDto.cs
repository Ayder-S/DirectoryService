namespace DS.Contracts.Departments.Get;

public record DepartmentDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public string Identifier { get; init; } = null!;
}