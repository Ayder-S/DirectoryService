using DS.Application.Abstractions;

namespace DS.Application.Features.DepartmentPositions.CreateRelation;

public record CreateDepartmentPositionCommand(Guid DepartmentId, Guid PositionId) : ICommand;