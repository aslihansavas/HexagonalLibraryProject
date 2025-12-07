using HexagonalLibraryProject.Domain.Entities;

namespace HexagonalLibraryProject.Domain.SecondaryPorts;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task CreateAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(Book book);
    Task SaveChangesAsync();
}

