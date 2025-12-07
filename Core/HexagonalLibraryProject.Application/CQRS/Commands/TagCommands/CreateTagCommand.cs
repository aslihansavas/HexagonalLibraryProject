using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;

namespace HexagonalLibraryProject.Application.CQRS.Commands.TagCommands;

public class CreateTagCommand : IRequest<CreateTagCommandResult>
{
    public string TagName { get; set; } = string.Empty;
}

