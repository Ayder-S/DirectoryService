using DS.Application.Abstractions;

namespace DS.Application.Features.Departments.DeleteDepartment;

public record DeleteDepartmentCommand(Guid DepartmentId) : ICommand;