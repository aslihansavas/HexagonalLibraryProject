using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.AuthorCommands;

public class CreateAuthorCommand : IRequest<CreateAuthorCommandResult>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

