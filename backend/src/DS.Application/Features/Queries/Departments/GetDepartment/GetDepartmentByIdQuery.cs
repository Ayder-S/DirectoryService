using DS.Application.Abstractions;
using DS.Contracts.Departments.Get;

namespace DS.Application.Features.Queries.Departments.GetDepartment;

public record GetDepartmentByIdQuery(Guid DepartmentId) : IQuery<GetDepartmentResponse>;