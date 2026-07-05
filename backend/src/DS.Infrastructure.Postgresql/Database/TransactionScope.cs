using CSharpFunctionalExtensions;
using DS.Application.Interfaces.Database;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Infrastructure.Postgresql.Database;

public class TransactionScope : ITransactionScope
{
    private readonly IDbContextTransaction _dbTransaction;
    private readonly ILogger<TransactionScope> _logger;
    
    public TransactionScope(IDbContextTransaction dbTransaction, ILogger<TransactionScope> logger)
    {
        _dbTransaction = dbTransaction;
        _logger = logger;
    }

    public async Task<UnitResult<Error>> CommitAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbTransaction.CommitAsync(cancellationToken);
            return UnitResult.Success<Error>();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Возникла ошибка при коммите транзакции");
            return Error.Failure("commit.transaction.failed", "Ошика при коммите транзакции");
        }
    }

    public async Task<UnitResult<Error>> RollbackAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbTransaction.RollbackAsync(cancellationToken);
            return UnitResult.Success<Error>();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Возникла ошибка при откате транзакции");
            return Error.Failure("rollback.transaction.failed", "Ошибка при откате транзакции");
        }
    }

    public async ValueTask DisposeAsync() => await _dbTransaction.DisposeAsync();
}