namespace DS.Contracts.Locations.Get;

public record GetAddressResponse
{
    public string Country { get; init; } = null!;
    public string Region { get; init; } = null!;
    public string City { get; init; } = null!;
    public string? Street { get; init; }
    public string? Building { get; init; }
    
}
