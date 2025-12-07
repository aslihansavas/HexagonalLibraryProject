using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.TagCommands;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.TagHandlers;

public class RemoveTagCommandHandler : IRequestHandler<RemoveTagCommand, RemoveTagCommandResult>
{
    private readonly ITagRepository _repository;

    public RemoveTagCommandHandler(ITagRepository repository)
    {
        _repository = repository;
    }

    public async Task<RemoveTagCommandResult> Handle(RemoveTagCommand request, CancellationToken cancellationToken)
    {
        Tag? tag = await _repository.GetByIdAsync(request.Id);
        if (tag == null) return new RemoveTagCommandResult { IsSuccess = false, Message = "Etiket bulunamadı." };

        await _repository.DeleteAsync(tag);
        return new RemoveTagCommandResult { IsSuccess = true, Message = "Etiket silindi." };
    }
}

