using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using DS.Contracts.Locations.Get;
using Microsoft.EntityFrameworkCore;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Queries.Locations.GetLocation;

public class GetLocationHandler : IQueryHandler<GetLocationResponse, GetLocationQuery>
{
    private readonly IReadDbContext _readDbContext;

    public GetLocationHandler(IReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<Result<GetLocationResponse, ErrorsList>> Handle(
        GetLocationQuery request, 
        CancellationToken cancellationToken)
    {
        var location = await _readDbContext.LocationsRead
            .Where(l => l.Id == request.LocationId)
            .Select(
                l => 
                    new GetLocationResponse(
                        l.Id, 
                        l.Name.Value, 
                        new GetAddressResponse(
                            l.Address.Country, 
                            l.Address.Region, 
                            l.Address.City,
                            l.Address.Street,
                            l.Address.Building), 
                        l.Timezone.Value,
                        l.IsActive,
                        l.CreatedAt, 
                        l.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (location is null)
            return Error.NotFound("location.not_found", "Локация не найдена").ToErrors();

        return location;
    }
}