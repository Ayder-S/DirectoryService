using DS.Application.Abstractions;
using DS.Application.Features.Commands.Positions.CreatePosition;
using DS.Application.Features.Commands.Positions.DeletePosition;
using DS.Application.Features.Commands.Positions.UpdatePositionName;
using DS.Contracts.Positions.Create;
using DS.Contracts.Positions.Update;
using Microsoft.AspNetCore.Mvc;
using Shared.Web.EndpointsResult;

namespace DS.Presenters.Controllers;

[ApiController]
[Route("api/positions")]
public class PositionsController : ControllerBase
{
    [HttpPost]
    public async Task<EndpointResult<Guid>> Create(
        [FromServices] ICommandHandler<Guid, CreatePositionCommand> handler,
        [FromBody] CreatePositionRequest request,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new CreatePositionCommand(request), cancellationToken);
    }

    [HttpPatch("{positionId:guid}")]
    public async Task<EndpointResult<Guid>> UpdateName(
        [FromRoute] Guid positionId,
        [FromServices] ICommandHandler<Guid, UpdatePositionNameCommand> handler,
        [FromBody] UpdatePositionNameRequest request,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new UpdatePositionNameCommand(positionId, request), cancellationToken);
    }

    [HttpDelete("{positionId:guid}")]
    public async Task<EndpointResult> Delete(
        [FromRoute] Guid positionId,
        [FromServices] ICommandHandler<DeletePositionCommand> handler,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new DeletePositionCommand(positionId), cancellationToken);
    }
}