using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.BookCommands;

public class UpdateBookCommand : IRequest<UpdateBookCommandResult>
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AuthorId { get; set; }
}

