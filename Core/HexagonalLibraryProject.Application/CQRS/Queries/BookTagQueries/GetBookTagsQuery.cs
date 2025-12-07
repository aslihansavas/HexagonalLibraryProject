using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;

namespace HexagonalLibraryProject.Application.CQRS.Queries.BookTagQueries;

public class GetBookTagsQuery : IRequest<List<GetBookTagsQueryResult>> { }

