using DS.Application.Abstractions;
using DS.Application.Features.Commands.Locations.CreateLocation;
using DS.Application.Features.Commands.Locations.DeleteLocation;
using DS.Application.Features.Commands.Locations.UpdateLocation;
using DS.Application.Features.Commands.Locations.UpdateLocationName;
using DS.Application.Features.Queries.Locations.GetLocation;
using DS.Application.Features.Queries.Locations.GetTopLocations;
using DS.Contracts.Locations.Create;
using DS.Contracts.Locations.Get;
using DS.Contracts.Locations.GetTop;
using DS.Contracts.Locations.Update;
using Microsoft.AspNetCore.Mvc;
using Shared.Web.EndpointsResult;

namespace DS.Presenters.Controllers;

[ApiController]
[Route("api/locations")]
public class LocationsController : ControllerBase
{
    [HttpPost]
    public async Task<EndpointResult<Guid>> Create(
        [FromServices] ICommandHandler<Guid, CreateLocationCommand> handler,
        [FromBody] CreateLocationRequest request,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new CreateLocationCommand(request), cancellationToken);
    }
    
    // [HttpGet]
    // public async Task<EndpointResult<PagedResult<GetPagedLocationsRequest>>> Get(
    //     [FromServices] IQueryHandler<PagedResult<GetPagedLocationsRequest>, GetLocationsQuery> handler,
    //     [FromQuery] GetPagedLocationsRequest request, 
    //     CancellationToken cancellationToken)
    // {
    //     return await handler.Handle(new GetLocationsQuery(request), cancellationToken);
    // } позже будет реализация 
    
    [HttpGet("{locationId:guid}")]
    public async Task<EndpointResult<GetLocationResponse>> GetById(
        [FromRoute] Guid locationId,
        [FromServices] IQueryHandler<GetLocationResponse, GetLocationQuery> queryHandler,
        CancellationToken cancellationToken)
    {
        return await queryHandler.Handle(new GetLocationQuery(locationId), cancellationToken);
    }
    
    [HttpGet("{locationId:guid}/dapper")]
    public async Task<EndpointResult<GetLocationResponse>> GetByIdDapper(
        [FromRoute] Guid locationId,
        [FromServices] GetLocationByIdDapperHandler queryHandler,
        CancellationToken cancellationToken)
    {
        return await queryHandler.Handle(new GetLocationQuery(locationId), cancellationToken);
    }
    
    [HttpGet("top")]
    public async Task<EndpointResult<IReadOnlyList<TopLocationDto>>> GetTop(
        [FromServices] IQueryHandler<IReadOnlyList<TopLocationDto>, GetTopLocationsQuery> queryHandler,
        CancellationToken cancellationToken)
    {
        return await queryHandler.Handle(new GetTopLocationsQuery(), cancellationToken);
    }
    
    [HttpPatch("{locationId:guid}")]
    public async Task<EndpointResult<Guid>> UpdateLocation(
        [FromRoute] Guid locationId,
        [FromServices] ICommandHandler<Guid, UpdateLocationCommand> handler,
        [FromBody] UpdateLocationRequest request,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new UpdateLocationCommand(locationId, request), cancellationToken);
    }
    
    [HttpPatch("{locationId:guid}/name")]
    public async Task<EndpointResult<Guid>> Update(
        [FromRoute] Guid locationId,
        [FromServices] ICommandHandler<Guid, UpdateLocationNameCommand> handler,
        [FromBody] UpdateLocationNameRequest request,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new UpdateLocationNameCommand(locationId, request), cancellationToken);
    }

    [HttpDelete("{locationId:guid}")]
    public async Task<EndpointResult> Delete(
        [FromRoute] Guid locationId,
        [FromServices] ICommandHandler<DeleteLocationCommand> handler,
        CancellationToken cancellationToken)
    {
        return await handler.Handle(new DeleteLocationCommand(locationId), cancellationToken);
    }
}