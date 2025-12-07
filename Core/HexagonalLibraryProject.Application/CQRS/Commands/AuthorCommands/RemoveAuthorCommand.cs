using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.AuthorCommands;

public class RemoveAuthorCommand : IRequest<RemoveAuthorCommandResult>
{
    public RemoveAuthorCommand(int id) => Id = id;
    public int Id { get; set; }
}

