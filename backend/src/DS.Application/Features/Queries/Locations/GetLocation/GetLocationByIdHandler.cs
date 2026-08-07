using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using DS.Application.Features.Queries.Departments.GetDepartment;
using DS.Contracts.Departments.Get;
using DS.Contracts.Locations.Get;
using Microsoft.EntityFrameworkCore;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Queries.Locations.GetLocation;

public class GetLocationByIdHandler : IQueryHandler<GetLocationResponse, GetLocationQuery>
{
    private readonly IReadDbContext _readDbContext;

    public GetLocationByIdHandler(IReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<Result<GetLocationResponse, ErrorsList>> Handle(
        GetLocationQuery request, 
        CancellationToken cancellationToken)
    {
        var location = await _readDbContext.LocationsRead
            .Where(l => l.Id == request.LocationId)
            .Select(l => new GetLocationResponse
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
                        Departments = _readDbContext.DepartmentsRead
                            .Where(d => _readDbContext.DepartmentLocationsRead
                                .Any(dl => dl.DepartmentId == d.Id && dl.LocationId == l.Id))
                            .OrderBy(d => d.Name)
                            .Select(d => new DepartmentDto
                            {
                                Id = d.Id,
                                Name = d.Name.Value,
                                Identifier = d.Identifier.Value,
                            }).ToList(),
                    })
            .FirstOrDefaultAsync(cancellationToken);

        if (location is null)
            return Error.NotFound("location.not_found", "Локация не найдена").ToErrors();

        return location;
    }
}