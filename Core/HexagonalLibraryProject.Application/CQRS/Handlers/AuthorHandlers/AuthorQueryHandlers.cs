using MediatR;
using HexagonalLibraryProject.Application.CQRS.Queries.AuthorQueries;
using HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;

namespace HexagonalLibraryProject.Application.CQRS.Handlers.AuthorHandlers;

public class GetAuthorsQueryHandler : IRequestHandler<GetAuthorsQuery, List<GetAuthorsQueryResult>>
{
    private readonly IAuthorRepository _repository;

    public GetAuthorsQueryHandler(IAuthorRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GetAuthorsQueryResult>> Handle(GetAuthorsQuery request, CancellationToken cancellationToken)
    {
        List<Author> authors = await _repository.GetAllAsync();
        return authors.Select(a => new GetAuthorsQueryResult
        {
            Id = a.Id,
            FirstName = a.FirstName,
            LastName = a.LastName
        }).ToList();
    }
}

public class GetAuthorByIdQueryHandler : IRequestHandler<GetAuthorByIdQuery, GetAuthorByIdQueryResult>
{
    private readonly IAuthorRepository _repository;

    public GetAuthorByIdQueryHandler(IAuthorRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetAuthorByIdQueryResult> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
    {
        Author? author = await _repository.GetByIdAsync(request.Id);
        if (author == null) return new GetAuthorByIdQueryResult();
        
        return new GetAuthorByIdQueryResult
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };
    }
}

