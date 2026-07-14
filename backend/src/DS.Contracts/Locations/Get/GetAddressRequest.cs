namespace DS.Contracts.Locations.Get;

public record GetAddressRequest(
    string Country,
    string Region,
    string City,
    string? Street,
    string? Building);