namespace HexagonalLibraryProject.Application.CQRS.Results.BookTagResults;

public class GetBookTagsByBookIdQueryResult
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int TagId { get; set; }
}

