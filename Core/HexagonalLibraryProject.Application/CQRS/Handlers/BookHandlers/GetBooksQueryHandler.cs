using MediatR;
using HexagonalLibraryProject.Application.CQRS.Queries.BookQueries;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookHandlers;

public class GetBooksQueryHandler : IRequestHandler<GetBooksQuery, List<GetBooksQueryResult>>
{
    private readonly IBookRepository _repository;

    public GetBooksQueryHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GetBooksQueryResult>> Handle(GetBooksQuery request, CancellationToken cancellationToken)
    {
        List<Book> books = await _repository.GetAllAsync();
        return books.Select(b => new GetBooksQueryResult
        {
            Id = b.Id,
            Title = b.Title,
            Price = b.Price,
            AuthorId = b.AuthorId
        }).ToList();
    }
}

