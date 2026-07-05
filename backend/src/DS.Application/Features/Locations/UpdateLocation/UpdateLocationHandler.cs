using CSharpFunctionalExtensions;
using DS.Application.Interfaces.Abstractions;
using DS.Application.Interfaces.Database;
using DS.Application.Validation;
using DS.Contracts.Locations.Update;
using DS.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Locations.UpdateLocation;

public class UpdateLocationHandler : ICommandHandler<Guid, UpdateLocationCommand>
{
    private readonly ILocationsRepository _locationsRepository;
    private readonly IValidator<UpdateLocationRequest> _validator;
    private readonly ITransactionManager _transactionManager;
    private readonly ILogger<UpdateLocationHandler> _logger;

    public UpdateLocationHandler(
        ILocationsRepository locationsRepository,
        IValidator<UpdateLocationRequest> validator,
        ITransactionManager transactionManager,
        ILogger<UpdateLocationHandler> logger)
    {
        _locationsRepository = locationsRepository;
        _validator = validator;
        _transactionManager = transactionManager;
        _logger = logger;
    }

    public async Task<Result<Guid, ErrorsList>> Handle(UpdateLocationCommand command, CancellationToken cancellationToken)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Тело запроса обязательно").ToErrors();
        
        var validationResult = await _validator.ValidateAsync(command.Request, cancellationToken);
        if (!validationResult.IsValid)
            return validationResult.ToErrors();
        
        var locationResult = await _locationsRepository.GetById(command.Id,  cancellationToken);
        if (locationResult.IsFailure)
            return locationResult.Error.ToErrors();
        
        var location = locationResult.Value;

        var name = Name.Create(command.Request.Name).Value;

        var address = Address.Create(
            command.Request.Address.Country,
            command.Request.Address.Region,
            command.Request.Address.City,
            command.Request.Address.Street,
            command.Request.Address.Building).Value;

        var timezone = Timezone.Create(command.Request.TimeZone).Value;

        if (await _locationsRepository.ExistsByNameWithoutId(name, command.Id, cancellationToken))
            return Error.Conflict("location.name.taken", $"Локация с названием '{name.Value}' уже существует").ToErrors();
        
        location.UpdateLocation(name, address, timezone);

        var updatedResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (updatedResult.IsFailure)
            return updatedResult.Error.ToErrors();
        
        _logger.LogInformation("Локация {LocationId} успешно обновлена", location.Id);

        return command.Id;
    }
}