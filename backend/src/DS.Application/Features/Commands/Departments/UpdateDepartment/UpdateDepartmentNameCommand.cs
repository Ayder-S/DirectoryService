using DS.Application.Abstractions;
using DS.Contracts.Departments.Update;

namespace DS.Application.Features.Commands.Departments.UpdateDepartment;

public record UpdateDepartmentNameCommand(Guid Id, UpdateDepartmentNameRequest Request) : ICommand;