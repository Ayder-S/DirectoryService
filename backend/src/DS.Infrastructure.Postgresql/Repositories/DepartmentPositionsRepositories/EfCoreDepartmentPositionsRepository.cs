using CSharpFunctionalExtensions;
using DS.Application.Database;
using DS.Domain.Relation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Infrastructure.Postgresql.Repositories.DepartmentPositionsRepositories;

public class EfCoreDepartmentPositionsRepository : IDepartmentPositionsRepository
{
    private readonly DirectoryServiceDbContext _dbContext;
    private readonly ILogger<EfCoreDepartmentPositionsRepository> _logger;

    public EfCoreDepartmentPositionsRepository(DirectoryServiceDbContext dbContext, ILogger<EfCoreDepartmentPositionsRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public Task<UnitResult<Error>> AddRelation(
        Guid departmentId,
        Guid positionId,
        CancellationToken cancellationToken)
    {
        var relation = DepartmentPosition.Create(departmentId, positionId);

        _dbContext.DepartmentPositions.Add(relation);

        return Task.FromResult(UnitResult.Success<Error>());
    }

    public async Task<UnitResult<Error>> DeleteRelation(
        Guid departmentId,
        Guid positionId,
        CancellationToken cancellationToken)
    {
        var relation = await _dbContext.DepartmentPositions
            .FirstOrDefaultAsync(dp => dp.DepartmentId == departmentId && dp.PositionId == positionId, cancellationToken);

        if (relation is null)
            return Error.NotFound("relation.notfound", "Связь не найдена");

        _dbContext.DepartmentPositions.Remove(relation);

        return UnitResult.Success<Error>();
    }

    public async Task<bool> DepPosRelationExists(Guid departmentId, Guid positionId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.DepartmentPositions.AnyAsync(dp => dp.DepartmentId == departmentId && dp.PositionId == positionId, cancellationToken);
    }

    public async Task RemoveByPositionId(Guid positionId, CancellationToken cancellationToken)
    {
        var relations = await _dbContext.DepartmentPositions
            .Where(dp => dp.PositionId == positionId)
            .ToListAsync(cancellationToken);

        if (relations.Count > 0)
            _dbContext.DepartmentPositions.RemoveRange(relations);
    }

    public async Task RemoveByDepartmentId(Guid departmentId, CancellationToken cancellationToken)
    {
        var relations = await _dbContext.DepartmentPositions
            .Where(dp => dp.DepartmentId == departmentId)
            .ToListAsync(cancellationToken);

        if (relations.Count > 0)
            _dbContext.DepartmentPositions.RemoveRange(relations);
    }
}