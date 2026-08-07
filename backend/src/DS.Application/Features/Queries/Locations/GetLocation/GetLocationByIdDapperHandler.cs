using CSharpFunctionalExtensions;
using Dapper;
using DS.Application.Abstractions;
using DS.Application.Database;
using DS.Application.Features.Queries.Departments.GetDepartment;
using DS.Contracts.Departments.Get;
using DS.Contracts.Locations.Get;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Queries.Locations.GetLocation;

public class GetLocationByIdDapperHandler : IQueryHandler<GetLocationResponse, GetLocationQuery>
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public GetLocationByIdDapperHandler(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<Result<GetLocationResponse, ErrorsList>> Handle(
        GetLocationQuery request,
        CancellationToken cancellationToken)
    {
        const string getLocationSql = """
                                      SELECT l.id,
                                             l.name,
                                             l.timezone,
                                             l.is_active,
                                             l.created_at,
                                             l.updated_at,
                                             l.address ->> 'country' AS country,
                                             l.address ->> 'region' AS region,
                                             l.address  ->> 'city' AS city,
                                             l.address ->> 'street' AS street,
                                             l.address ->> 'building' AS building,
                                             d.id,
                                             d.name,
                                             d.identifier
                                      FROM locations AS l
                                      LEFT JOIN department_locations AS dl ON dl.location_id = l.id
                                      LEFT JOIN departments AS d on d.id = dl.department_id
                                      WHERE l.Id = @locationId
                                      ORDER BY d.Name
                                      """;
            
        using var connection = await _dbConnectionFactory.CreateConnectionAsync(cancellationToken);
        GetLocationResponse? location = null;

        await connection.QueryAsync<GetLocationResponse, GetAddressResponse, DepartmentDto, GetLocationResponse>(
            new CommandDefinition(
                getLocationSql,
                new { locationId = request.LocationId },
                cancellationToken: cancellationToken),
            map: (l, a, d) =>
            {
                location ??= l with { Address = a };

                if (d is not null && d.Id != Guid.Empty)
                    location.Departments.Add(d);

                return location;
            },
            splitOn: "country,id");
        
        if (location is null)
            return Error.NotFound("location.not_found", "Локация не найдена").ToErrors();
        
        return location;
    }
}