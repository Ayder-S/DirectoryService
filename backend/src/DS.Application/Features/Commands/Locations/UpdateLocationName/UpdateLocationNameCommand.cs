using DS.Application.Abstractions;
using DS.Contracts.Locations.Update;

namespace DS.Application.Features.Commands.Locations.UpdateLocationName;

public record UpdateLocationNameCommand(Guid Id, UpdateLocationNameRequest Request) : ICommand;
