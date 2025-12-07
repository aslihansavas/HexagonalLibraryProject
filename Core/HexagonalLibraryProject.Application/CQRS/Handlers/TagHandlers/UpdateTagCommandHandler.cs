using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.TagCommands;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.TagHandlers;

public class UpdateTagCommandHandler : IRequestHandler<UpdateTagCommand, UpdateTagCommandResult>
{
    private readonly ITagRepository _repository;

    public UpdateTagCommandHandler(ITagRepository repository)
    {
        _repository = repository;
    }

    public async Task<UpdateTagCommandResult> Handle(UpdateTagCommand request, CancellationToken cancellationToken)
    {
        Tag? tag = await _repository.GetByIdAsync(request.Id);
        if (tag == null) return new UpdateTagCommandResult { IsSuccess = false, Message = "Etiket bulunamadı." };

        tag.TagName = request.TagName;
        tag.UpdatedDate = DateTime.Now;
        await _repository.SaveChangesAsync();
        return new UpdateTagCommandResult { IsSuccess = true, Message = "Etiket güncellendi." };
    }
}

