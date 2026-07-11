using DS.Application.Abstractions;

namespace DS.Application.Features.Locations.DeleteLocation;

public record DeleteLocationCommand(Guid LocationId) : ICommand;