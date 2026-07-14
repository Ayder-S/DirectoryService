using DS.Application.Abstractions;

namespace DS.Application.Features.Commands.Positions.DeletePosition;

public record DeletePositionCommand(Guid PositionId) : ICommand;