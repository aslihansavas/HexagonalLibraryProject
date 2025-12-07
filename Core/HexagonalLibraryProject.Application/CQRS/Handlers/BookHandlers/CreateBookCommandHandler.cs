using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.BookCommands;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookHandlers;

public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, CreateBookCommandResult>
{
    private readonly IBookRepository _repository;

    public CreateBookCommandHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateBookCommandResult> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        Book book = new()
        {
            Title = request.Title,
            Price = request.Price,
            AuthorId = request.AuthorId,
            CreatedDate = DateTime.Now
        };
        await _repository.CreateAsync(book);
        return new CreateBookCommandResult
        {
            Id = book.Id,
            IsSuccess = true,
            Message = "Kitap oluşturuldu."
        };
    }
}

