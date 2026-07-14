using DS.Application.Abstractions;
using DS.Contracts.Locations.Create;

namespace DS.Application.Features.Commands.Locations.CreateLocation;

public record CreateLocationCommand(CreateLocationRequest Request) : ICommand;