namespace HexagonalLibraryProject.Domain.Entities;

public class Author : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    // Relational Properties
    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}

