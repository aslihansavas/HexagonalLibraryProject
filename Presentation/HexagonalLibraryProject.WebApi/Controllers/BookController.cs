using MediatR;
using Microsoft.AspNetCore.Mvc;
using HexagonalLibraryProject.Application.CQRS.Commands.BookCommands;
using HexagonalLibraryProject.Application.CQRS.Queries.BookQueries;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;

namespace HexagonalLibraryProject.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IMediator _mediator;

    public BookController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetBooks()
    {
        List<GetBooksQueryResult> result = await _mediator.Send(new GetBooksQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBook(int id)
    {
        GetBookByIdQueryResult result = await _mediator.Send(new GetBookByIdQuery(id));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateBook(CreateBookCommand command)
    {
        CreateBookCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateBook(UpdateBookCommand command)
    {
        UpdateBookCommandResult result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        RemoveBookCommandResult result = await _mediator.Send(new RemoveBookCommand(id));
        return Ok(result);
    }
}

