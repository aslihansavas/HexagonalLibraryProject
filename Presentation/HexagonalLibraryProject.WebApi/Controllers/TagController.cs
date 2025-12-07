using MediatR;
using Microsoft.AspNetCore.Mvc;
using HexagonalLibraryProject.Application.CQRS.Commands.TagCommands;
using HexagonalLibraryProject.Application.CQRS.Queries.TagQueries;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;

namespace HexagonalLibraryProject.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagController : ControllerBase
{
    private readonly IMediator _mediator;

    public TagController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetTags()
    {
        List<GetTagsQueryResult> result = await _mediator.Send(new GetTagsQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTag(int id)
    {
        GetTagByIdQueryResult result = await _mediator.Send(new GetTagByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTag(CreateTagCommand command)
    {
        CreateTagCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateTag(UpdateTagCommand command)
    {
        UpdateTagCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTag(int id)
    {
        RemoveTagCommandResult result = await _mediator.Send(new RemoveTagCommand(id));
        return Ok(result);
    }
}

