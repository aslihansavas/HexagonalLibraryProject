using MediatR;
using HexagonalLibraryProject.Application.CQRS.Results.BookResults;

namespace HexagonalLibraryProject.Application.CQRS.Queries.BookQueries;

public class GetBooksQuery : IRequest<List<GetBooksQueryResult>> { }

