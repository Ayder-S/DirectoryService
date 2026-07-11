using DS.Application.Abstractions;
using DS.Contracts.Positions.Create;

namespace DS.Application.Features.Positions.CreatePosition;

public record CreatePositionCommand(CreatePositionRequest Request) : ICommand;