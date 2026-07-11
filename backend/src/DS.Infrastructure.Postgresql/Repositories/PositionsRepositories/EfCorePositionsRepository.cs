using CSharpFunctionalExtensions;
using DS.Application.Database;
using DS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Infrastructure.Postgresql.Repositories.PositionsRepositories;

public class EfCorePositionsRepository : IPositionsRepository
{
    private readonly DirectoryServiceDbContext _dbContext;
    private readonly ILogger<EfCorePositionsRepository> _logger;

    public EfCorePositionsRepository(DirectoryServiceDbContext dbContext, ILogger<EfCorePositionsRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public Task<Result<Guid, Error>> Add(Position position, CancellationToken cancellationToken)
    {
        _dbContext.Positions.Add(position);

        return Task.FromResult<Result<Guid, Error>>(position.Id);
    }

    public async Task<Result<Position, Error>> GetById(Guid positionId, CancellationToken cancellationToken)
    {
        try
        {
            var position = await _dbContext.Positions.FirstOrDefaultAsync(p => p.Id == positionId, cancellationToken);

            if (position is null)
                return Error.NotFound("position.not_found", $"Должность {positionId} не найдена");

            return position;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Не удалось получить должность {PositionId}", positionId);
            return Error.Failure("position.get.failed", "Не удалось получить должность");
        }
    }
}