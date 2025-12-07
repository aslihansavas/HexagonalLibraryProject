using MediatR;
using HexagonalLibraryProject.Application.CQRS.Queries.BookQueries;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookHandlers;

public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, GetBookByIdQueryResult>
{
    private readonly IBookRepository _repository;

    public GetBookByIdQueryHandler(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetBookByIdQueryResult> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        Book? book = await _repository.GetByIdAsync(request.Id);
        if (book == null) return new GetBookByIdQueryResult();

        return new GetBookByIdQueryResult
        {
            Id = book.Id,
            Title = book.Title,
            Price = book.Price,
            AuthorId = book.AuthorId
        };
    }
}

