using CSharpFunctionalExtensions;
using DS.Application.Interfaces.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using Shared.Kernel.AppFails;

namespace DS.Infrastructure.Postgresql.Database;

public class TransactionManager : ITransactionManager
{
    private readonly DirectoryServiceDbContext _dbContext;
    private readonly ILogger _logger;
    private readonly ILoggerFactory _loggerFactory;

    public TransactionManager(
        DirectoryServiceDbContext dbContext,
        ILogger<TransactionManager> logger,
        ILoggerFactory loggerFactory)
    {
        _dbContext = dbContext;
        _logger = logger;
        _loggerFactory = loggerFactory;
    }
    
    public async Task<Result<ITransactionScope, Error>> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        try
        {
            var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            
            var transactionScopeLogger = _loggerFactory.CreateLogger<TransactionScope>(); 
            
            var transactionScope = new TransactionScope(transaction, transactionScopeLogger);

            return transactionScope;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Возникла ошибка при попытке начать транзакцию");
            return Error.Failure("begin.transaction.failed", "Ошибка при попытке начать транзакцию");
        }
    }

    public async Task<UnitResult<Error>> SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return UnitResult.Success<Error>();
        }
        catch (DbUpdateConcurrencyException dbUpdateConcurrencyException)
        {
            _logger.LogError(dbUpdateConcurrencyException, "Ошибка при попытке конкурентного доступа к данным");
            return Error.Conflict("concurrency.conflict", "Данные были изменены другим процессом");
        }
        catch (DbUpdateException dbUpdateException)
        {
            _logger.LogError(dbUpdateException, "Возникла ошибка в БД при сохранении изменений");

            if (dbUpdateException.InnerException is PostgresException postgresException)
            {
                return postgresException.SqlState switch
                {
                    PostgresErrorCodes.UniqueViolation => Error.Conflict("unique.record.already.exists", "Запись с таким уникальным значением уже существует"),
                    PostgresErrorCodes.ForeignKeyViolation => Error.NotFound("link.to.non_existed.entity", "Ссылка на несуществующую сущность"),
                    _ => Error.Failure("infrastructure.error", "непредвиденная ошибка инфраструктуры")
                };
            }

            return Error.Failure("infrastructure.error", "непредвиденная ошибка инфраструктуры");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Возникла ошибка при сохранении изменений");
            return Error.Failure("save.changes.failed", "Ошибка при сохранении изменений");
        }
    }
}