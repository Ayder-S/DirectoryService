namespace DS.Contracts.Locations.Get;

public record GetAddressResponse(
    string Country,
    string Region,
    string City,
    string? Street,
    string? Building);