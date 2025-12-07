using MediatR;
using HexagonalLibraryProject.Application.CQRS.Queries.TagQueries;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.TagHandlers;

public class GetTagsQueryHandler : IRequestHandler<GetTagsQuery, List<GetTagsQueryResult>>
{
    private readonly ITagRepository _repository;

    public GetTagsQueryHandler(ITagRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GetTagsQueryResult>> Handle(GetTagsQuery request, CancellationToken cancellationToken)
    {
        List<Tag> tags = await _repository.GetAllAsync();
        return tags.Select(t => new GetTagsQueryResult
        {
            Id = t.Id,
            TagName = t.TagName
        }).ToList();
    }
}

