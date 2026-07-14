using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using DS.Application.Validation;
using DS.Contracts.Positions.Update;
using DS.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Commands.Positions.UpdatePositionName;

public class UpdatePositionNameHandler : ICommandHandler<Guid, UpdatePositionNameCommand>
{
    private readonly IPositionsRepository _positionsRepository;
    private readonly IValidator<UpdatePositionNameRequest> _validator;
    private readonly ITransactionManager _transactionManager;
    private readonly ILogger<UpdatePositionNameHandler> _logger;

    public UpdatePositionNameHandler(
        IPositionsRepository positionsRepository,
        IValidator<UpdatePositionNameRequest> validator,
        ITransactionManager transactionManager,
        ILogger<UpdatePositionNameHandler> logger)
    {
        _positionsRepository = positionsRepository;
        _validator = validator;
        _transactionManager = transactionManager;
        _logger = logger;
    }

    public async Task<Result<Guid, ErrorsList>> Handle(UpdatePositionNameCommand command, CancellationToken cancellationToken)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Тело запроса обязательно").ToErrors();

        var validationResult = await _validator.ValidateAsync(command.Request, cancellationToken);
        if (!validationResult.IsValid)
            return validationResult.ToErrors();

        var positionResult = await _positionsRepository.GetById(command.Id, cancellationToken);
        if (positionResult.IsFailure)
            return positionResult.Error.ToErrors();

        var name = Name.Create(command.Request.Name).Value;

        var position = positionResult.Value;

        position.Rename(name);

        var saveResult = await _transactionManager.SaveChangesAsync(cancellationToken);
        if (saveResult.IsFailure)
            return saveResult.Error.ToErrors();

        _logger.LogInformation("Название должности {PositionId} успешно обновлено на название {PositionName}", position.Id, name.Value);

        return command.Id;
    }
}