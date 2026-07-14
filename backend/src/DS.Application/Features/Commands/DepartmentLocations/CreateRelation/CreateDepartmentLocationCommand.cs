using DS.Application.Abstractions;

namespace DS.Application.Features.Commands.DepartmentLocations.CreateRelation;

public record CreateDepartmentLocationCommand(Guid DepartmentId, Guid LocationId) : ICommand;