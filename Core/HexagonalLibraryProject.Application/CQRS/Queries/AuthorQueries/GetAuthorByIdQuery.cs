using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;

namespace HexagonalLibraryProject.Application.CQRS.Queries.AuthorQueries;

public class GetAuthorByIdQuery : IRequest<GetAuthorByIdQueryResult>
{
    public GetAuthorByIdQuery(int id) => Id = id;
    public int Id { get; set; }
}

