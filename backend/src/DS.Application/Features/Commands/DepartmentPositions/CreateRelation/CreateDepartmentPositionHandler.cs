using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Commands.DepartmentPositions.CreateRelation;

public class CreateDepartmentPositionHandler : ICommandHandler<CreateDepartmentPositionCommand>
{
    private readonly IDepartmentsRepository _departmentsRepository;
    private readonly IPositionsRepository _positionsRepository;
    private readonly IDepartmentPositionsRepository _departmentPositionsRepository;
    private readonly ITransactionManager _transactionManager;
    private readonly ILogger<CreateDepartmentPositionHandler> _logger;

    public CreateDepartmentPositionHandler(
        IDepartmentsRepository departmentsRepository,
        IPositionsRepository positionsRepository,
        IDepartmentPositionsRepository departmentPositionsRepository,
        ITransactionManager transactionManager,
        ILogger<CreateDepartmentPositionHandler> logger)
    {
        _departmentsRepository = departmentsRepository;
        _positionsRepository = positionsRepository;
        _departmentPositionsRepository = departmentPositionsRepository;
        _transactionManager = transactionManager;
        _logger = logger;
    }

    public async Task<UnitResult<ErrorsList>> Handle(CreateDepartmentPositionCommand command, CancellationToken cancellationToken)
    {
        var departmentResult = await _departmentsRepository.GetById(command.DepartmentId, cancellationToken);
        if (departmentResult.IsFailure)
            return departmentResult.Error.ToErrors();

        var positionResult = await _positionsRepository.GetById(command.PositionId, cancellationToken);
        if (positionResult.IsFailure)
            return positionResult.Error.ToErrors();

        bool exists = await _departmentPositionsRepository.DepPosRelationExists(command.DepartmentId, command.PositionId, cancellationToken);
        if (exists)
            return Error.Conflict("departmentPositions.relation.already_exists", $"Связь между Подразделением {command.DepartmentId} и Должностью {command.PositionId} уже существует").ToErrors();

        var relationResult = await _departmentPositionsRepository.AddRelation(command.DepartmentId, command.PositionId, cancellationToken);
        if (relationResult.IsFailure)
            return relationResult.Error.ToErrors();

        var saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
            return saveResult.Error.ToErrors();

        _logger.LogInformation("Связь между Подразделением {DepartmentId} и Должностью {PositionId} успешно создана", command.DepartmentId, command.PositionId);

        return UnitResult.Success<ErrorsList>();
    }
}