using DS.Application.Abstractions;

namespace DS.Application.Features.Commands.Locations.DeleteLocation;

public record DeleteLocationCommand(Guid LocationId) : ICommand;