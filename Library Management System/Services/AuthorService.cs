using Library_Management_System.Data;
using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Services;

public class AuthorService : IAuthorService
{
    private readonly LibraryDbContext _context;

    public AuthorService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Author>> GetAllAsync()
    {
        return await _context.Authors.AsNoTracking().ToListAsync();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _context.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<Author> AddAsync(Author author)
    {
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author;
    }

    public async Task<bool> UpdateAsync(int id, Author author)
    {
        var existing = await _context.Authors.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        existing.FirstName = author.FirstName;
        existing.LastName = author.LastName;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Authors.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        _context.Authors.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
