using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using DS.Contracts.Departments.Get;
using Microsoft.EntityFrameworkCore;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Queries.Departments.GetDepartment;

public class GetDepartmentHandler : IQueryHandler<GetDepartmentResponse, GetDepartmentQuery>
{
    private readonly IReadDbContext _readDbContext;

    public GetDepartmentHandler(IReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<Result<GetDepartmentResponse, ErrorsList>> Handle(
        GetDepartmentQuery request,
        CancellationToken cancellationToken)
    {
        var department = await _readDbContext.DepartmentsRead
            .Where(d => d.Id == request.DepartmentId)
            .Select(d =>
                new GetDepartmentResponse(
                    d.Id,
                    d.ParentId,
                    d.Name.Value,
                    d.Identifier.Value,
                    d.Path.Value,
                    d.Depth.Value,
                    d.IsActive,
                    d.CreatedAt,
                    d.UpdatedAt))
            .FirstOrDefaultAsync(cancellationToken);

        if (department is null)
            return Error.NotFound("department.not_found", "Подразделение не найдено").ToErrors();
        
        return department;
    }
}