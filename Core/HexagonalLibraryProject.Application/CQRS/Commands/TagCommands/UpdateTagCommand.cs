using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.TagCommands;

public class UpdateTagCommand : IRequest<UpdateTagCommandResult>
{
    public int Id { get; set; }
    public string TagName { get; set; } = string.Empty;
}

