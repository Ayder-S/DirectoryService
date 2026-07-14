using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Commands.DepartmentPositions.DeleteRelation;

public class DeleteDepartmentPositionHandler : ICommandHandler<DeleteDepartmentPositionCommand>
{
    private readonly IDepartmentPositionsRepository _departmentPositionsRepository;
    private readonly ITransactionManager _transactionManager;
    private readonly ILogger<DeleteDepartmentPositionHandler> _logger;

    public DeleteDepartmentPositionHandler(
        IDepartmentPositionsRepository departmentPositionsRepository,
        ITransactionManager transactionManager,
        ILogger<DeleteDepartmentPositionHandler> logger)
    {
        _departmentPositionsRepository = departmentPositionsRepository;
        _transactionManager = transactionManager;
        _logger = logger;
    }

    public async Task<UnitResult<ErrorsList>> Handle(DeleteDepartmentPositionCommand command, CancellationToken cancellationToken)
    {
        var deleteRelationResult =
            await _departmentPositionsRepository.DeleteRelation(command.DepartmentId, command.PositionId, cancellationToken);
        if (deleteRelationResult.IsFailure)
            return deleteRelationResult.Error.ToErrors();

        var saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
            return saveResult.Error.ToErrors();

        _logger.LogInformation("Связь между Подразделением {DepartmentId} и Должностью {PositionId} успешно удалена", command.DepartmentId, command.PositionId);

        return UnitResult.Success<ErrorsList>();
    }
}