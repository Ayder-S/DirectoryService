namespace DS.Contracts.Departments.Get;

public record GetDepartmentResponse(
    Guid Id,
    Guid? ParentId,
    string Name,
    string Identifier,
    string Path,
    short Depth,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);