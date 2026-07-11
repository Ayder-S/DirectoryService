using CSharpFunctionalExtensions;
using DS.Application.Database;
using DS.Domain.Entities;
using DS.Domain.Relation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Infrastructure.Postgresql.Repositories.DepartmentLocationsRepositories;

public class EfCoreDepartmentLocationsRepository : IDepartmentLocationsRepository
{
    private readonly DirectoryServiceDbContext _dbContext;
    private readonly ILogger<EfCoreDepartmentLocationsRepository> _logger;
    
    public EfCoreDepartmentLocationsRepository(DirectoryServiceDbContext dbContext, ILogger<EfCoreDepartmentLocationsRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }
    
    public Task<UnitResult<Error>> AddRelation(
        Guid departmentId, 
        Guid locationId, 
        CancellationToken cancellationToken)
    {
        var relation = DepartmentLocation.Create(departmentId, locationId);
            
        _dbContext.DepartmentLocations.Add(relation);
            
        return Task.FromResult(UnitResult.Success<Error>());    
    }

    public async Task<UnitResult<Error>> DeleteRelation(
        Guid departmentId, 
        Guid locationId, 
        CancellationToken cancellationToken)
    {
        var relation = await _dbContext.DepartmentLocations
            .FirstOrDefaultAsync(dl => dl.DepartmentId == departmentId && dl.LocationId == locationId,  cancellationToken);
        
        if (relation is null)
            return Error.NotFound("relation.notfound", "Связь не найдена");
        
        _dbContext.DepartmentLocations.Remove(relation);
        
        return UnitResult.Success<Error>();
    }

    public async Task<bool> DepLocRelationExists(Guid departmentId, Guid locationId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.DepartmentLocations.AnyAsync(dl => dl.DepartmentId == departmentId && dl.LocationId == locationId, cancellationToken);
    }

    public async Task RemoveByLocationId(Guid locationId, CancellationToken cancellationToken)
    {
        var relations = await _dbContext.DepartmentLocations
            .Where(dl => dl.LocationId == locationId)
            .ToListAsync(cancellationToken);

        if (relations.Count > 0)
            _dbContext.DepartmentLocations.RemoveRange(relations);
    }

    public async Task RemoveByDepartmentId(Guid departmentId, CancellationToken cancellationToken)
    {
        var relations = await _dbContext.DepartmentLocations
            .Where(dl => dl.DepartmentId == departmentId)
            .ToListAsync(cancellationToken);

        if (relations.Count > 0)
            _dbContext.DepartmentLocations.RemoveRange(relations);
    }
}