using HexagonalLibraryProject.Domain.Entities;

namespace HexagonalLibraryProject.Domain.SecondaryPorts;

public interface IAuthorRepository
{
    Task<List<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);
    Task CreateAsync(Author author);
    Task UpdateAsync(Author author);
    Task DeleteAsync(Author author);
    Task SaveChangesAsync();
}

