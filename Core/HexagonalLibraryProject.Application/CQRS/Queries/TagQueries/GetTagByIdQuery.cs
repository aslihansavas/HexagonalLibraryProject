using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;

namespace HexagonalLibraryProject.Application.CQRS.Queries.TagQueries;

public class GetTagByIdQuery : IRequest<GetTagByIdQueryResult>
{
    public GetTagByIdQuery(int id) => Id = id;
    public int Id { get; set; }
}

