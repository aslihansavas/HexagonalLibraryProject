using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.AuthorCommands;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.AuthorHandlers;

public class UpdateAuthorCommandHandler : IRequestHandler<UpdateAuthorCommand, UpdateAuthorCommandResult>
{
    private readonly IAuthorRepository _repository;

    public UpdateAuthorCommandHandler(IAuthorRepository repository)
    {
        _repository = repository;
    }

    public async Task<UpdateAuthorCommandResult> Handle(UpdateAuthorCommand request, CancellationToken cancellationToken)
    {
        Author? author = await _repository.GetByIdAsync(request.Id);
        if (author == null) return new UpdateAuthorCommandResult { IsSuccess = false, Message = "Yazar bulunamadı." };

        author.FirstName = request.FirstName;
        author.LastName = request.LastName;
        author.UpdatedDate = DateTime.Now;
        await _repository.SaveChangesAsync();
        return new UpdateAuthorCommandResult { IsSuccess = true, Message = "Yazar güncellendi." };
    }
}

