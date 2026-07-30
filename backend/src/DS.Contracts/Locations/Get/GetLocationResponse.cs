using DS.Contracts.Departments.Get;

namespace DS.Contracts.Locations.Get;

public record GetLocationResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public GetAddressResponse Address { get; init; } = null!;
    public string Timezone { get; init; } = null!;
    public bool IsActive { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public List<DepartmentDto> Departments { get; init; } = [];
}
