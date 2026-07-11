using CSharpFunctionalExtensions;
using Shared.Kernel.AppFails;

namespace DS.Application.Database;

public interface IDepartmentPositionsRepository
{
    Task<UnitResult<Error>> AddRelation(Guid departmentId, Guid positionId, CancellationToken cancellationToken);

    Task<UnitResult<Error>> DeleteRelation(Guid departmentId, Guid positionId, CancellationToken cancellationToken);

    Task<bool> DepPosRelationExists(Guid departmentId, Guid positionId, CancellationToken cancellationToken);

    Task RemoveByPositionId(Guid positionId, CancellationToken cancellationToken);

    Task RemoveByDepartmentId(Guid departmentId, CancellationToken cancellationToken);
}