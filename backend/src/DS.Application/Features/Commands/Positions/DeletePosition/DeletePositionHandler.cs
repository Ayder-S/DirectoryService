using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Commands.Positions.DeletePosition;

public class DeletePositionHandler : ICommandHandler<DeletePositionCommand>
{
    private readonly IPositionsRepository _positionsRepository;
    private readonly IDepartmentPositionsRepository _departmentPositionsRepository;
    private readonly ITransactionManager _transactionManager;
    private readonly ILogger<DeletePositionHandler> _logger;

    public DeletePositionHandler(
        IPositionsRepository positionsRepository,
        IDepartmentPositionsRepository departmentPositionsRepository,
        ITransactionManager transactionManager,
        ILogger<DeletePositionHandler> logger)
    {
        _positionsRepository = positionsRepository;
        _departmentPositionsRepository = departmentPositionsRepository;
        _transactionManager = transactionManager;
        _logger = logger;
    }

    public async Task<UnitResult<ErrorsList>> Handle(DeletePositionCommand command, CancellationToken cancellationToken)
    {
        var positionResult = await _positionsRepository.GetById(command.PositionId, cancellationToken);
        if (positionResult.IsFailure)
            return positionResult.Error.ToErrors();

        positionResult.Value.Deactivate();

        await _departmentPositionsRepository.RemoveByPositionId(command.PositionId, cancellationToken);

        var saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
            return saveResult.Error.ToErrors();

        _logger.LogInformation("Должность {PositionId} успешно удалена вместе со связями", command.PositionId);

        return UnitResult.Success<ErrorsList>();
    }
}