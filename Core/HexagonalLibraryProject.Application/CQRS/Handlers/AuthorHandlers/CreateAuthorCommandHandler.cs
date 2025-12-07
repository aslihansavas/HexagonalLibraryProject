using MediatR;
using HexagonalLibraryProject.Application.CQRS.Commands.AuthorCommands;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.AuthorHandlers;

public class CreateAuthorCommandHandler : IRequestHandler<CreateAuthorCommand, CreateAuthorCommandResult>
{
    private readonly IAuthorRepository _repository;

    public CreateAuthorCommandHandler(IAuthorRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateAuthorCommandResult> Handle(CreateAuthorCommand request, CancellationToken cancellationToken)
    {
        Author author = new()
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            CreatedDate = DateTime.Now
        };
        await _repository.CreateAsync(author);
        return new CreateAuthorCommandResult
        {
            Id = author.Id,
            IsSuccess = true,
            Message = "Yazar oluşturuldu."
        };
    }
}

