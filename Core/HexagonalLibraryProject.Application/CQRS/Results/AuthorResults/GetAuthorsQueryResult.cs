namespace HexagonalLibraryProject.Application.CQRS.Results.AuthorResults;


public class GetAuthorsQueryResult
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

