using MediatR;
using Microsoft.AspNetCore.Mvc;
using HexagonalLibraryProject.Application.CQRS.Commands.BookTagCommands;
using HexagonalLibraryProject.Application.CQRS.Queries.BookTagQueries;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;

namespace HexagonalLibraryProject.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookTagController : ControllerBase
{
    private readonly IMediator _mediator;

    public BookTagController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetBookTags()
    {
        List<GetBookTagsQueryResult> result = await _mediator.Send(new GetBookTagsQuery());
        return Ok(result);
    }

    [HttpGet("book/{bookId}")]
    public async Task<IActionResult> GetBookTagsByBookId(int bookId)
    {
        List<GetBookTagsByBookIdQueryResult> result = await _mediator.Send(new GetBookTagsByBookIdQuery(bookId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBookTag(CreateBookTagCommand command)
    {
        CreateBookTagCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBookTag(int id)
    {
        RemoveBookTagCommandResult result = await _mediator.Send(new RemoveBookTagCommand(id));
        return Ok(result);
    }
}

