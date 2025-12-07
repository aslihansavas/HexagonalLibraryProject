using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.BookTagCommands;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookTagHandlers;

public class RemoveBookTagCommandHandler : IRequestHandler<RemoveBookTagCommand, RemoveBookTagCommandResult>
{
    private readonly IBookTagRepository _repository;

    public RemoveBookTagCommandHandler(IBookTagRepository repository)
    {
        _repository = repository;
    }

    public async Task<RemoveBookTagCommandResult> Handle(RemoveBookTagCommand request, CancellationToken cancellationToken)
    {
        BookTag? bookTag = await _repository.GetByIdAsync(request.Id);
        if (bookTag == null) return new RemoveBookTagCommandResult { IsSuccess = false, Message = "Kitap-Etiket ilişkisi bulunamadı." };

        await _repository.DeleteAsync(bookTag);
        return new RemoveBookTagCommandResult { IsSuccess = true, Message = "Kitap-Etiket ilişkisi silindi." };
    }
}

