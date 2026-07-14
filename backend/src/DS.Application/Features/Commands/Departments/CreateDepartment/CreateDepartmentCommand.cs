using DS.Application.Abstractions;
using DS.Contracts.Departments.Create;

namespace DS.Application.Features.Commands.Departments.CreateDepartment;

public record CreateDepartmentCommand(CreateDepartmentRequest Request) : ICommand;