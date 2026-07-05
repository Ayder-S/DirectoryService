using CSharpFunctionalExtensions;
using Shared.Kernel.AppFails;

namespace DS.Application.Interfaces.Database;

public interface ITransactionScope : IAsyncDisposable
{
    Task<UnitResult<Error>> CommitAsync(CancellationToken cancellationToken);

    Task<UnitResult<Error>> RollbackAsync(CancellationToken cancellationToken);
}