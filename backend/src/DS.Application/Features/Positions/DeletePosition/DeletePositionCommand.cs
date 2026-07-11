using DS.Application.Abstractions;

namespace DS.Application.Features.Positions.DeletePosition;

public record DeletePositionCommand(Guid PositionId) : ICommand;