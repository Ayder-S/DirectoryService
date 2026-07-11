using CSharpFunctionalExtensions;
using DS.Domain.Entities;
using Shared.Kernel.AppFails;

namespace DS.Application.Database;

public interface IPositionsRepository
{
    Task<Result<Guid, Error>> Add(Position position, CancellationToken cancellationToken);

    Task<Result<Position, Error>> GetById(Guid positionId, CancellationToken cancellationToken);
}