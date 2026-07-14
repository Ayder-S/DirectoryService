using DS.Application.Abstractions;
using DS.Contracts.Locations.Get;

namespace DS.Application.Features.Queries.Locations.GetLocation;

public record GetLocationQuery(Guid LocationId) : IQuery<GetLocationResponse>;