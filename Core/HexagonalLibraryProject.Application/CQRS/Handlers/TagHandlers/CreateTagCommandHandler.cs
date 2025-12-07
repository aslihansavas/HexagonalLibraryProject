using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.TagCommands;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.TagHandlers;

public class CreateTagCommandHandler : IRequestHandler<CreateTagCommand, CreateTagCommandResult>
{
    private readonly ITagRepository _repository;

    public CreateTagCommandHandler(ITagRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateTagCommandResult> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        Tag tag = new()
        {
            TagName = request.TagName,
            CreatedDate = DateTime.Now
        };
        await _repository.CreateAsync(tag);
        return new CreateTagCommandResult
        {
            Id = tag.Id,
            IsSuccess = true,
            Message = "Etiket oluşturuldu."
        };
    }
}

