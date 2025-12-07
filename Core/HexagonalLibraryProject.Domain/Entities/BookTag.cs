namespace HexagonalLibraryProject.Domain.Entities;

public class BookTag : BaseEntity
{
    public int BookId { get; set; }
    public int TagId { get; set; }

    // Relational Properties
    public virtual Book Book { get; set; } = null!;
    public virtual Tag Tag { get; set; } = null!;
}

