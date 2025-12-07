using MediatR;
using HexagonalLibraryProject.Application.CQRS.Queries.TagQueries;
using HexagonalLibraryProject.Application.CQRS.Results.TagResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.TagHandlers;

public class GetTagByIdQueryHandler : IRequestHandler<GetTagByIdQuery, GetTagByIdQueryResult>
{
    private readonly ITagRepository _repository;

    public GetTagByIdQueryHandler(ITagRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetTagByIdQueryResult> Handle(GetTagByIdQuery request, CancellationToken cancellationToken)
    {
        Tag? tag = await _repository.GetByIdAsync(request.Id);
        if (tag == null) return new GetTagByIdQueryResult();

        return new GetTagByIdQueryResult
        {
            Id = tag.Id,
            TagName = tag.TagName
        };
    }
}

