using DS.Application.Abstractions;
using DS.Application.Features.Commands.DepartmentPositions.CreateRelation;
using DS.Application.Features.Commands.DepartmentPositions.DeleteRelation;
using Microsoft.AspNetCore.Mvc;
using Shared.Web.EndpointsResult;

namespace DS.Presenters.Controllers;

[ApiController]
[Route("api/departments/{departmentId:guid}/positions")]
public class DepartmentPositionsController : ControllerBase
{
    [HttpPost("{positionId:guid}")]
    public async Task<EndpointResult> Create(
        [FromRoute] Guid departmentId,
        [FromRoute] Guid positionId,
        [FromServices] ICommandHandler<CreateDepartmentPositionCommand> handler,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new CreateDepartmentPositionCommand(departmentId, positionId), cancellationToken);
    }

    [HttpDelete("{positionId:guid}")]
    public async Task<EndpointResult> Delete(
        [FromRoute] Guid departmentId,
        [FromRoute] Guid positionId,
        [FromServices] ICommandHandler<DeleteDepartmentPositionCommand> handler,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new DeleteDepartmentPositionCommand(departmentId, positionId), cancellationToken);
    }
}