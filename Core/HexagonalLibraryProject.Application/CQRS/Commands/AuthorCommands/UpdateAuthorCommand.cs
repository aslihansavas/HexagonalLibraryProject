using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.AuthorCommands;

public class UpdateAuthorCommand : IRequest<UpdateAuthorCommandResult>
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

