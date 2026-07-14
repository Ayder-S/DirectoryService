using DS.Application.Abstractions;

namespace DS.Application.Features.Commands.DepartmentPositions.CreateRelation;

public record CreateDepartmentPositionCommand(Guid DepartmentId, Guid PositionId) : ICommand;