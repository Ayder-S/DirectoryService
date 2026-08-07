using DS.Application.Abstractions;
using DS.Contracts.Departments.Get;
using Shared.Kernel.Pagination;

namespace DS.Application.Features.Queries.Departments.GetDepartment;

public record GetDepartmentsQuery(GetDepartmentsRequest Request) : IQuery<PagedResult<DepartmentListItemDto>>;