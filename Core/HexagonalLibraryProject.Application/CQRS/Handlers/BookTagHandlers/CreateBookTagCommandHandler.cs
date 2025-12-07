using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.BookTagCommands;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookTagHandlers;

public class CreateBookTagCommandHandler : IRequestHandler<CreateBookTagCommand, CreateBookTagCommandResult>
{
    private readonly IBookTagRepository _repository;

    public CreateBookTagCommandHandler(IBookTagRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateBookTagCommandResult> Handle(CreateBookTagCommand request, CancellationToken cancellationToken)
    {
        BookTag bookTag = new()
        {
            BookId = request.BookId,
            TagId = request.TagId,
            CreatedDate = DateTime.Now
        };
        await _repository.CreateAsync(bookTag);
        return new CreateBookTagCommandResult
        {
            Id = bookTag.Id,
            IsSuccess = true,
            Message = "Kitap-Etiket ilişkisi oluşturuldu."
        };
    }
}

