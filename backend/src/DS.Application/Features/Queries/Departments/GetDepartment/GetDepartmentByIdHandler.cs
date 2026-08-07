using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using DS.Contracts.Departments.Get;
using Microsoft.EntityFrameworkCore;
using Shared.Kernel.AppFails;

namespace DS.Application.Features.Queries.Departments.GetDepartment;

public class GetDepartmentByIdHandler : IQueryHandler<GetDepartmentResponse, GetDepartmentByIdQuery>
{
    private readonly IReadDbContext _readDbContext;

    public GetDepartmentByIdHandler(IReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<Result<GetDepartmentResponse, ErrorsList>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var department = await _readDbContext.DepartmentsRead
            .Where(d => d.Id == request.DepartmentId)
            .Select(d => new GetDepartmentResponse
            {
                Id = d.Id,
                ParentId = d.ParentId,
                Name = d.Name.Value,
                Identifier = d.Identifier.Value,
                Path = d.Path.Value,
                Depth = d.Depth.Value,
                IsActive = d.IsActive,
                CreatedAt = d.CreatedAt,
                UpdatedAt = d.UpdatedAt,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (department is null)
            return Error.NotFound("department.not_found", "Подразделение не найдено").ToErrors();
        
        return department;
    }
}