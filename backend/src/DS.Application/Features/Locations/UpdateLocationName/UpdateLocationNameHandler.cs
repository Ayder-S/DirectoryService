using CSharpFunctionalExtensions;
using DS.Application.Interfaces.Abstractions;
using DS.Application.Interfaces.Database;
using DS.Application.Validation;
using DS.Contracts.Locations.Update;
using DS.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Locations.UpdateLocationName;

public class UpdateLocationNameHandler : ICommandHandler<Guid, UpdateLocationNameCommand>
{
    private readonly ILocationsRepository _locationsRepository;
    private readonly IValidator<UpdateLocationNameRequest> _validator;
    private readonly ITransactionManager _transactionManager;
    private readonly ILogger<UpdateLocationNameHandler> _logger;

    public UpdateLocationNameHandler(
        ILocationsRepository locationsRepository,
        IValidator<UpdateLocationNameRequest> validator,
        ITransactionManager transactionManager,
        ILogger<UpdateLocationNameHandler> logger)
    {
        _locationsRepository = locationsRepository;
        _validator = validator;
        _transactionManager = transactionManager;
        _logger = logger;
    }

    public async Task<Result<Guid, ErrorsList>> Handle(UpdateLocationNameCommand command, CancellationToken cancellationToken)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Тело запроса обязательно").ToErrors();
        
        var validationResult = await _validator.ValidateAsync(command.Request, cancellationToken);
        if (!validationResult.IsValid)
            return validationResult.ToErrors();
        
        var locationResult = await _locationsRepository.GetById(command.Id, cancellationToken);
        if (locationResult.IsFailure)
            return locationResult.Error.ToErrors();
        
        var name = Name.Create(command.Request.Name).Value;
        
        if (await _locationsRepository.ExistsByNameWithoutId(name, command.Id, cancellationToken))
            return Error.Conflict("location.name.taken", $"Локация с названием '{name.Value}' уже существует").ToErrors();
        
        var location = locationResult.Value;

        location.RenameLocation(name);

        var renameResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (renameResult.IsFailure)
            return renameResult.Error.ToErrors();
        
        _logger.LogInformation("Название локации {LocationId} успешно обновлено на название {LocationName}",  location.Id, name.Value);

        return command.Id;
    }
}