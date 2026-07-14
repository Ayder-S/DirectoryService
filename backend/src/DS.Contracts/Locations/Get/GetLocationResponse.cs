namespace DS.Contracts.Locations.Get;

public record GetLocationResponse(
    Guid Id,
    string Name,
    GetAddressResponse Address,
    string Timezone,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt);