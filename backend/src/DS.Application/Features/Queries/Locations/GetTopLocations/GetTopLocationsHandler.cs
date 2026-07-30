using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using DS.Contracts.Locations.Get;
using DS.Contracts.Locations.GetTop;
using Microsoft.EntityFrameworkCore;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Queries.Locations.GetTopLocations;

public class GetTopLocationsHandler : IQueryHandler<IReadOnlyList<TopLocationDto>, GetTopLocationsQuery>
{
    private readonly IReadDbContext _readDbContext;

    public GetTopLocationsHandler(IReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<Result<IReadOnlyList<TopLocationDto>, ErrorsList>> Handle(
        GetTopLocationsQuery request,
        CancellationToken cancellationToken)
    {
        var locations = await _readDbContext.LocationsRead
            .OrderByDescending(l => _readDbContext.DepartmentLocationsRead.Count(dl => dl.LocationId == l.Id))
            .ThenBy(l => l.Name)
            .ThenBy(l => l.Id)
            .Take(5)
            .Select(l => new TopLocationDto
            {
                Id = l.Id,
                Name = l.Name.Value,
                Address = new GetAddressResponse
                {
                    Country = l.Address.Country,
                    Region = l.Address.Region,
                    City = l.Address.City,
                    Street = l.Address.Street,
                    Building = l.Address.Building,
                },
                DepartmentCount = _readDbContext.DepartmentLocationsRead
                    .Count(dl => dl.LocationId == l.Id),
            })
            .ToListAsync(cancellationToken);
        return locations;
    }
}