using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.BookCommands;

public class CreateBookCommand : IRequest<CreateBookCommandResult>
{
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AuthorId { get; set; }
}

