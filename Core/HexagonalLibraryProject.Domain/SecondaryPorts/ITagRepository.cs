using HexagonalLibraryProject.Domain.Entities;

namespace HexagonalLibraryProject.Domain.SecondaryPorts;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync();
    Task<Tag?> GetByIdAsync(int id);
    Task CreateAsync(Tag tag);
    Task UpdateAsync(Tag tag);
    Task DeleteAsync(Tag tag);
    Task SaveChangesAsync();
}

