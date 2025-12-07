using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;

namespace HexagonalLibraryProject.Application.CQRS.Queries.TagQueries;

public class GetTagsQuery : IRequest<List<GetTagsQueryResult>> { }

