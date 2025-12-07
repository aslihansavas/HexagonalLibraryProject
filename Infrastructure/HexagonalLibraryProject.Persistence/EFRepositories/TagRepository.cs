using Microsoft.EntityFrameworkCore;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;
using HexagonalLibraryProject.Persistence.EFData;

namespace HexagonalLibraryProject.Persistence.EFRepositories;

public class TagRepository : ITagRepository
{
    private readonly LibraryContext _context;

    public TagRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<List<Tag>> GetAllAsync()
    {
        return await _context.Tags.ToListAsync();
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await _context.Tags.FindAsync(id);
    }

    public async Task CreateAsync(Tag tag)
    {
        await _context.Tags.AddAsync(tag);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tag tag)
    {
        _context.Tags.Update(tag);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Tag tag)
    {
        _context.Tags.Remove(tag);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

