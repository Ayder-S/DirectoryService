using DS.Application.Abstractions;
using DS.Application.Features.Commands.Departments.CreateDepartment;
using DS.Application.Features.Commands.Departments.DeleteDepartment;
using DS.Application.Features.Commands.Departments.UpdateDepartment;
using DS.Application.Features.Queries.Departments.GetDepartment;
using DS.Contracts.Departments.Create;
using DS.Contracts.Departments.Get;
using DS.Contracts.Departments.Update;
using Microsoft.AspNetCore.Mvc;
using Shared.Kernel.AppFails;
using Shared.Kernel.Pagination;
using Shared.Web.EndpointsResult;

namespace DS.Presenters.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController : ControllerBase
{
    [HttpPost]
    public async Task<EndpointResult<Guid>> Create(
        [FromServices] ICommandHandler<Guid, CreateDepartmentCommand> handler,
        [FromBody] CreateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new CreateDepartmentCommand(request), cancellationToken);
    }

    [HttpGet("{departmentId:guid}")]
    public async Task<EndpointResult<GetDepartmentResponse>> GetById(
        [FromRoute] Guid departmentId,
        [FromServices] IQueryHandler<GetDepartmentResponse, GetDepartmentByIdQuery> queryHandler,
        CancellationToken cancellationToken)
    {
        return await queryHandler.Handle(new GetDepartmentByIdQuery(departmentId), cancellationToken);
    }
    
    [HttpGet]
    public async Task<EndpointResult<PagedResult<DepartmentListItemDto>>> Get(
        [FromQuery] GetDepartmentsRequest request,
        [FromServices] IQueryHandler<PagedResult<DepartmentListItemDto>, GetDepartmentsQuery> queryHandler,
        CancellationToken cancellationToken)
    {
        return await queryHandler.Handle(new GetDepartmentsQuery(request), cancellationToken);
    }

    // [HttpPut("{departmentId:guid}")]
    // public async Task<EndpointResult<Guid>> UpdateDepartment(
    //     [FromRoute] Guid departmentId,
    //     [FromServices] ICommandHandler<Guid, UpdateDepartmentNameCommand> handler,
    //     [FromBody] UpdateDepartmentNameRequest request,
    //     CancellationToken cancellationToken)
    // {
    //     return await handler.Handle(new UpdateDepartmentNameCommand(departmentId, request), cancellationToken);
    // }
    
    [HttpPatch("{departmentId:guid}")]
    public async Task<EndpointResult<Guid>> Update(
        [FromRoute] Guid departmentId,
        [FromServices] ICommandHandler<Guid, UpdateDepartmentNameCommand> handler,
        [FromBody] UpdateDepartmentNameRequest request,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new UpdateDepartmentNameCommand(departmentId, request), cancellationToken);
    }

    [HttpDelete("{departmentId:guid}")]
    public async Task<EndpointResult> Delete(
        [FromRoute] Guid departmentId,
        [FromServices] ICommandHandler<DeleteDepartmentCommand> handler,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new DeleteDepartmentCommand(departmentId), cancellationToken);
    }
}