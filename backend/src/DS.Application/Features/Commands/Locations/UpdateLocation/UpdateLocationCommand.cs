using DS.Application.Abstractions;
using DS.Contracts.Locations.Update;

namespace DS.Application.Features.Commands.Locations.UpdateLocation;

public record UpdateLocationCommand(Guid Id, UpdateLocationRequest Request) : ICommand;