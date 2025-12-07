namespace HexagonalLibraryProject.Application.CQRS.Results.TagResults;

public class GetTagByIdQueryResult
{
    public int Id { get; set; }
    public string TagName { get; set; } = string.Empty;
}

