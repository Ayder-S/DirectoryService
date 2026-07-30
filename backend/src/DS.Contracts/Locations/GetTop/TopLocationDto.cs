using DS.Contracts.Locations.Get;

namespace DS.Contracts.Locations.GetTop;

public record TopLocationDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public GetAddressResponse Address { get; init; } = null!;
    public int DepartmentCount { get; init; }
}