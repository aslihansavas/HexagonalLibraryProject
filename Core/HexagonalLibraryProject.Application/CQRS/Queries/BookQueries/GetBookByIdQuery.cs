using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;

namespace HexagonalLibraryProject.Application.CQRS.Queries.BookQueries;

public class GetBookByIdQuery : IRequest<GetBookByIdQueryResult>
{
    public GetBookByIdQuery(int id) => Id = id;
    public int Id { get; set; }
}

