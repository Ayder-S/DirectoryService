using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Commands.Departments.DeleteDepartment;

public class DeleteDepartmentHandler : ICommandHandler<DeleteDepartmentCommand>
{
    private readonly IDepartmentsRepository _departmentsRepository;
    private readonly IDepartmentLocationsRepository _departmentLocationsRepository;
    private readonly IDepartmentPositionsRepository _departmentPositionsRepository;
    private readonly ITransactionManager _transactionManager;
    private readonly ILogger<DeleteDepartmentHandler> _logger;

    public DeleteDepartmentHandler(
        IDepartmentsRepository departmentsRepository,
        IDepartmentLocationsRepository departmentLocationsRepository,
        IDepartmentPositionsRepository departmentPositionsRepository,
        ITransactionManager transactionManager,
        ILogger<DeleteDepartmentHandler> logger)
    {
        _departmentsRepository = departmentsRepository;
        _departmentLocationsRepository = departmentLocationsRepository;
        _departmentPositionsRepository = departmentPositionsRepository;
        _transactionManager = transactionManager;
        _logger = logger;
    }

    public async Task<UnitResult<ErrorsList>> Handle(DeleteDepartmentCommand command, CancellationToken cancellationToken)
    {
        var departmentResult = await _departmentsRepository.GetById(command.DepartmentId, cancellationToken);
        if (departmentResult.IsFailure)
            return departmentResult.Error.ToErrors();

        departmentResult.Value.Deactivate();

        await _departmentLocationsRepository.RemoveByDepartmentId(command.DepartmentId, cancellationToken);
        await _departmentPositionsRepository.RemoveByDepartmentId(command.DepartmentId, cancellationToken);

        var saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
            return saveResult.Error.ToErrors();

        _logger.LogInformation("Подразделение {DepartmentId} успешно удалено вместе со связями", command.DepartmentId);

        return UnitResult.Success<ErrorsList>();
    }
}