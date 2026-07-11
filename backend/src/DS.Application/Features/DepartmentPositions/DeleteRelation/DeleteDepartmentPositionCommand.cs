using DS.Application.Abstractions;

namespace DS.Application.Features.DepartmentPositions.DeleteRelation;

public record DeleteDepartmentPositionCommand(Guid DepartmentId, Guid PositionId) : ICommand;