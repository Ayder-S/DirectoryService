using CSharpFunctionalExtensions;
using Shared.Kernel.AppFails;

namespace DS.Application.Interfaces.Database;

public interface ITransactionManager
{
    Task<Result<ITransactionScope, Error>> BeginTransactionAsync(CancellationToken cancellationToken);

    Task<UnitResult<Error>> SaveChangesAsync(CancellationToken cancellationToken);
}