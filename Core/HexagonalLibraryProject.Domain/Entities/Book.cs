namespace HexagonalLibraryProject.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AuthorId { get; set; }

    // Relational Properties
    public virtual Author Author { get; set; } = null!;
    public virtual ICollection<BookTag> BookTags { get; set; } = new List<BookTag>();
}

