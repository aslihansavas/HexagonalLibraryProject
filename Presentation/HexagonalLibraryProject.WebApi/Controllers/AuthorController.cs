using MediatR;
using Microsoft.AspNetCore.Mvc;
using HexagonalLibraryProject.Application.CQRS.Commands.AuthorCommands;
using HexagonalLibraryProject.Application.CQRS.Queries.AuthorQueries;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;

namespace HexagonalLibraryProject.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthorController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAuthors()
    {
        List<GetAuthorsQueryResult> result = await _mediator.Send(new GetAuthorsQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAuthor(int id)
    {
        GetAuthorByIdQueryResult result = await _mediator.Send(new GetAuthorByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAuthor(CreateAuthorCommand command)
    {
        CreateAuthorCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateAuthor(UpdateAuthorCommand command)
    {
        UpdateAuthorCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        RemoveAuthorCommandResult result = await _mediator.Send(new RemoveAuthorCommand(id));
        return Ok(result);
    }
}

