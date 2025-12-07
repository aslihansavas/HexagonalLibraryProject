using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.BookTagCommands;

public class CreateBookTagCommand : IRequest<CreateBookTagCommandResult>
{
    public int BookId { get; set; }
    public int TagId { get; set; }
}

