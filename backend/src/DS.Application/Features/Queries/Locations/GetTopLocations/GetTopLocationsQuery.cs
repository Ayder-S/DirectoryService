using DS.Application.Abstractions;
using DS.Contracts.Locations.GetTop;

namespace DS.Application.Features.Queries.Locations.GetTopLocations;

public record GetTopLocationsQuery() : IQuery<IReadOnlyList<TopLocationDto>>;