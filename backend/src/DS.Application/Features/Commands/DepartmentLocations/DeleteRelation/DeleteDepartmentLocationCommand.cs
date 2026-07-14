using DS.Application.Abstractions;

namespace DS.Application.Features.Commands.DepartmentLocations.DeleteRelation;

public record DeleteDepartmentLocationCommand(Guid DepartmentId, Guid LocationId) : ICommand;