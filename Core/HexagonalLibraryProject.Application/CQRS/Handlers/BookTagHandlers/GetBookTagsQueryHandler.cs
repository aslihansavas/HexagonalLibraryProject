using MediatR;
using HexagonalLibraryProject.Application.CQRS.Queries.BookTagQueries;
using HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.BookTagHandlers;

public class GetBookTagsQueryHandler : IRequestHandler<GetBookTagsQuery, List<GetBookTagsQueryResult>>
{
    private readonly IBookTagRepository _repository;

    public GetBookTagsQueryHandler(IBookTagRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GetBookTagsQueryResult>> Handle(GetBookTagsQuery request, CancellationToken cancellationToken)
    {
        List<BookTag> bookTags = await _repository.GetAllAsync();
        return bookTags.Select(bt => new GetBookTagsQueryResult
        {
            Id = bt.Id,
            BookId = bt.BookId,
            TagId = bt.TagId
        }).ToList();
    }
}

