namespace HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;

// Query Results
public class GetBookTagsQueryResult
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int TagId { get; set; }
}

