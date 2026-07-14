using DS.Application.Abstractions;

namespace DS.Application.Features.Commands.DepartmentPositions.DeleteRelation;

public record DeleteDepartmentPositionCommand(Guid DepartmentId, Guid PositionId) : ICommand;