using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.BookCommands;

public class RemoveBookCommand : IRequest<RemoveBookCommandResult>
{
    public RemoveBookCommand(int id) => Id = id;
    public int Id { get; set; }
}

