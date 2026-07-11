using DS.Application.Abstractions;
using DS.Contracts.Positions.Update;

namespace DS.Application.Features.Positions.UpdatePositionName;

public record UpdatePositionNameCommand(Guid Id, UpdatePositionNameRequest Request) : ICommand;