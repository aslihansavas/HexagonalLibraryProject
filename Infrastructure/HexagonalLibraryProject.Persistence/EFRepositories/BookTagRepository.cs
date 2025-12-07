using Microsoft.EntityFrameworkCore;
using HexagonalLibraryProject.Domain.Entities;
using HexagonalLibraryProject.Domain.SecondaryPorts;
using HexagonalLibraryProject.Persistence.EFData;

namespace HexagonalLibraryProject.Persistence.EFRepositories;

public class BookTagRepository : IBookTagRepository
{
    private readonly LibraryContext _context;

    public BookTagRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<List<BookTag>> GetAllAsync()
    {
        return await _context.BookTags.ToListAsync();
    }

    public async Task<BookTag?> GetByIdAsync(int id)
    {
        return await _context.BookTags.FindAsync(id);
    }

    public async Task<List<BookTag>> GetByBookIdAsync(int bookId)
    {
        return await _context.BookTags.Where(bt => bt.BookId == bookId).ToListAsync();
    }

    public async Task<List<BookTag>> GetByTagIdAsync(int tagId)
    {
        return await _context.BookTags.Where(bt => bt.TagId == tagId).ToListAsync();
    }

    public async Task CreateAsync(BookTag bookTag)
    {
        await _context.BookTags.AddAsync(bookTag);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(BookTag bookTag)
    {
        _context.BookTags.Remove(bookTag);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

