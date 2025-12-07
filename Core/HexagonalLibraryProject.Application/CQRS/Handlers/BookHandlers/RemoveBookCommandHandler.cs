using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.BookCommands;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookHandlers;

public class RemoveBookCommandHandler : IRequestHandler<RemoveBookCommand, RemoveBookCommandResult>
{
    private readonly IBookRepository _repository;

    public RemoveBookCommandHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<RemoveBookCommandResult> Handle(RemoveBookCommand request, CancellationToken cancellationToken)
    {
        Book? book = await _repository.GetByIdAsync(request.Id);
        if (book == null) return new RemoveBookCommandResult { IsSuccess = false, Message = "Kitap bulunamadı." };

        await _repository.DeleteAsync(book);
        return new RemoveBookCommandResult { IsSuccess = true, Message = "Kitap silindi." };
    }
}

