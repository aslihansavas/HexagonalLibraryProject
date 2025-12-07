using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.BookTagCommands;

public class RemoveBookTagCommand : IRequest<RemoveBookTagCommandResult>
{
    public RemoveBookTagCommand(int id) => Id = id;
    public int Id { get; set; }
}

