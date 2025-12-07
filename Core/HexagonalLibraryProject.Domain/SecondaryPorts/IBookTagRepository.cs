using HexagonalLibraryProject.Domain.Entities;

namespace HexagonalLibraryProject.Domain.SecondaryPorts;

public interface IBookTagRepository
{
    Task<List<BookTag>> GetAllAsync();
    Task<BookTag?> GetByIdAsync(int id);
    Task<List<BookTag>> GetByBookIdAsync(int bookId);
    Task<List<BookTag>> GetByTagIdAsync(int tagId);
    Task CreateAsync(BookTag bookTag);
    Task DeleteAsync(BookTag bookTag);
    Task SaveChangesAsync();
}

