using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.BookCommands;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookHandlers;

public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, UpdateBookCommandResult>
{
    private readonly IBookRepository _repository;

    public UpdateBookCommandHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<UpdateBookCommandResult> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        Book? book = await _repository.GetByIdAsync(request.Id);
        if (book == null) return new UpdateBookCommandResult { IsSuccess = false, Message = "Kitap bulunamadı." };

        book.Title = request.Title;
        book.Price = request.Price;
        book.AuthorId = request.AuthorId;
        book.UpdatedDate = DateTime.Now;
        await _repository.SaveChangesAsync();
        return new UpdateBookCommandResult { IsSuccess = true, Message = "Kitap güncellendi." };
    }
}

