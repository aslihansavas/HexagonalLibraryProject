using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;

namespace HexagonalLibraryProject.Application.CQRS.Queries.BookTagQueries;

public class GetBookTagsByBookIdQuery : IRequest<List<GetBookTagsByBookIdQueryResult>>
{
    public GetBookTagsByBookIdQuery(int bookId) => BookId = bookId;
    public int BookId { get; set; }
}

