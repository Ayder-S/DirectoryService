using CSharpFunctionalExtensions;
using Shared.Kernel.AppFails;

namespace DS.Application.Database;

public interface IDepartmentLocationsRepository
{
    Task<UnitResult<Error>> AddRelation(Guid departmentId, Guid locationId, CancellationToken cancellationToken);
    
    Task<UnitResult<Error>> DeleteRelation(Guid departmentId, Guid locationId, CancellationToken cancellationToken);
    
    Task<bool> DepLocRelationExists(Guid departmentId, Guid locationId, CancellationToken cancellationToken);

    Task RemoveByLocationId(Guid locationId, CancellationToken cancellationToken);

    Task RemoveByDepartmentId(Guid departmentId, CancellationToken cancellationToken);
}