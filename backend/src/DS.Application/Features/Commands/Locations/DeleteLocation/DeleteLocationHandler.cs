using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Commands.Locations.DeleteLocation;

public class DeleteLocationHandler : ICommandHandler<DeleteLocationCommand>
{
    private readonly ILocationsRepository _locationsRepository;
    private readonly IDepartmentLocationsRepository _departmentLocationsRepository;
    private readonly ITransactionManager _transactionManager;
    private readonly ILogger<DeleteLocationHandler> _logger;

    public DeleteLocationHandler(
        ILocationsRepository locationsRepository,
        IDepartmentLocationsRepository departmentLocationsRepository,
        ITransactionManager transactionManager,
        ILogger<DeleteLocationHandler> logger)
    {
        _locationsRepository = locationsRepository;
        _departmentLocationsRepository = departmentLocationsRepository;
        _transactionManager = transactionManager;
        _logger = logger;
    }

    public async Task<UnitResult<ErrorsList>> Handle(DeleteLocationCommand command, CancellationToken cancellationToken)
    {
        var locationResult = await _locationsRepository.GetById(command.LocationId, cancellationToken);
        if (locationResult.IsFailure)
            return locationResult.Error.ToErrors();

        locationResult.Value.Deactivate();

        await _departmentLocationsRepository.RemoveByLocationId(command.LocationId, cancellationToken);

        var saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
            return saveResult.Error.ToErrors();

        _logger.LogInformation("Локация {LocationId} успешно удалена вместе со связями", command.LocationId);

        return UnitResult.Success<ErrorsList>();
    }
}