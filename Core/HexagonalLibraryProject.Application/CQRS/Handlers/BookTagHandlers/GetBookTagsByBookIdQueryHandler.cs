using MediatR;
using HexagonalLibraryProject.Application.CQRS.Queries.BookTagQueries;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookTagHandlers;

public class GetBookTagsByBookIdQueryHandler : IRequestHandler<GetBookTagsByBookIdQuery, List<GetBookTagsByBookIdQueryResult>>
{
    private readonly IBookTagRepository _repository;

    public GetBookTagsByBookIdQueryHandler(IBookTagRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GetBookTagsByBookIdQueryResult>> Handle(GetBookTagsByBookIdQuery request, CancellationToken cancellationToken)
    {
        List<BookTag> bookTags = await _repository.GetByBookIdAsync(request.BookId);
        return bookTags.Select(bt => new GetBookTagsByBookIdQueryResult
        {
            Id = bt.Id,
            BookId = bt.BookId,
            TagId = bt.TagId
        }).ToList();
    }
}

