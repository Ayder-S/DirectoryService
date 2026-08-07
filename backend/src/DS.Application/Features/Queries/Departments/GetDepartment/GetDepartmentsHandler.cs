using CSharpFunctionalExtensions;
using DS.Application.Abstractions;
using DS.Application.Database;
using DS.Application.Validation;
using DS.Contracts.Departments.Get;
using DS.Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Shared.Kernel.AppFails;
using Shared.Kernel.Pagination;

namespace DS.Application.Features.Queries.Departments.GetDepartment;

public class GetDepartmentsHandler : IQueryHandler<PagedResult<DepartmentListItemDto>, GetDepartmentsQuery>
{
    private readonly IReadDbContext _readDbContext;
    private readonly IValidator<GetDepartmentsRequest> _validator;

    public GetDepartmentsHandler(IReadDbContext readDbContext, IValidator<GetDepartmentsRequest> validator)
    {
        _readDbContext = readDbContext;
        _validator = validator;
    }
    
    public async Task<Result<PagedResult<DepartmentListItemDto>, ErrorsList>> Handle(
        GetDepartmentsQuery query,
        CancellationToken cancellationToken)
    {
        var request = query.Request;
        
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            return validationResult.ToErrors();
        
        var departmentsQuery = _readDbContext.DepartmentsRead;
        
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            string search = request.Search.ToLower();
            
            departmentsQuery = departmentsQuery
                .Where(d => EF.Functions
                    .Like(((string)d.Name).ToLower(), $"%{search}%"));
        }
        
        int totalCount = await departmentsQuery.CountAsync(cancellationToken);

        var departments = await ApplySorting(
                departmentsQuery, 
                request.SortBy,
                request.SortDir)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new DepartmentListItemDto
            {
                Id = d.Id,
                Name = d.Name.Value,
                Path = d.Path.Value,
                Depth = d.Depth.Value,
                CreatedAt = d.CreatedAt,
            })
            .ToListAsync(cancellationToken);
        
        return new PagedResult<DepartmentListItemDto>(
            departments,
            request.Page,
            request.PageSize,
            totalCount);
    }
    
    private static IOrderedQueryable<Department> ApplySorting(
        IQueryable<Department> departmentsQuery,                                             
        string? sortBy,                                                                      
        string? sortDir)                                                                     
    {                                                                                        
        bool descending = DepartmentsSorting.Descending                                      
            .Equals(sortDir, StringComparison.OrdinalIgnoreCase);                            
                                                                                               
        bool byCreatedAt = DepartmentsSorting.ByCreatedAt                                    
            .Equals(sortBy, StringComparison.OrdinalIgnoreCase);                             
                                                                                               
        IOrderedQueryable<Department> sorted = (byCreatedAt, descending) switch              
        {                                                                                    
            (true, true) => departmentsQuery.OrderByDescending(d => d.CreatedAt),            
            (true, false) => departmentsQuery.OrderBy(d => d.CreatedAt),                     
            (false, true) => departmentsQuery.OrderByDescending(d => d.Name),                
            (false, false) => departmentsQuery.OrderBy(d => d.Name),                         
        };                                                                                   
                                                                                               
        return sorted.ThenBy(d => d.Id);                                                     
    }    
}