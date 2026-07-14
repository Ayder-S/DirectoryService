using DS.Application.Abstractions;
using DS.Contracts.Departments.Get;

namespace DS.Application.Features.Queries.Departments.GetDepartment;

public record GetDepartmentQuery(Guid DepartmentId) : IQuery<GetDepartmentResponse>;