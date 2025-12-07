using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.TagCommands;

public class RemoveTagCommand : IRequest<RemoveTagCommandResult>
{
    public RemoveTagCommand(int id) => Id = id;
    public int Id { get; set; }
}

