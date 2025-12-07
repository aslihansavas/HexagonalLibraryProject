using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;

namespace HexagonalLibraryProject.Application.CQRS.Queries.AuthorQueries;

public class GetAuthorsQuery : IRequest<List<GetAuthorsQueryResult>> { }

