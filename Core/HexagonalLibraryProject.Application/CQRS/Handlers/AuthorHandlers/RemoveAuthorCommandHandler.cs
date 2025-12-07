using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.AuthorCommands;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.AuthorHandlers;

public class RemoveAuthorCommandHandler : IRequestHandler<RemoveAuthorCommand, RemoveAuthorCommandResult>
{
    private readonly IAuthorRepository _repository;

    public RemoveAuthorCommandHandler(IAuthorRepository repository)
    {
        _repository = repository;
    }

    public async Task<RemoveAuthorCommandResult> Handle(RemoveAuthorCommand request, CancellationToken cancellationToken)
    {
        Author? author = await _repository.GetByIdAsync(request.Id);
        if (author == null) return new RemoveAuthorCommandResult { IsSuccess = false, Message = "Yazar bulunamadı." };

        await _repository.DeleteAsync(author);
        return new RemoveAuthorCommandResult { IsSuccess = true, Message = "Yazar silindi." };
    }
}

