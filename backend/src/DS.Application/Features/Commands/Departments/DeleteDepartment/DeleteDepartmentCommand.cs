using DS.Application.Abstractions;

namespace DS.Application.Features.Commands.Departments.DeleteDepartment;

public record DeleteDepartmentCommand(Guid DepartmentId) : ICommand;