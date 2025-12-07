namespace HexagonalLibraryProject.Domain.Entities;

public class Tag : BaseEntity
{
    public string TagName { get; set; } = string.Empty;

    // Relational Properties
    public virtual ICollection<BookTag> BookTags { get; set; } = new List<BookTag>();
}

