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
                    new GetLocationResponse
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
                        Timezone = l.Timezone.Value,
                        IsActive = l.IsActive,
                        CreatedAt = l.CreatedAt,
                        UpdatedAt = l.UpdatedAt,
                    })
            .FirstOrDefaultAsync(cancellationToken);

        if (location is null)
            return Error.NotFound("location.not_found", "Локация не найдена").ToErrors();

        return location;
    }
}