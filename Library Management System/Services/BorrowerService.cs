using Library_Management_System.Data;
using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Services;

public class BorrowerService : IBorrowerService
{
    private readonly LibraryDbContext _context;

    public BorrowerService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Borrower>> GetAllAsync()
    {
        return await _context.Borrowers.AsNoTracking().ToListAsync();
    }

    public async Task<Borrower?> GetByIdAsync(int id)
    {
        return await _context.Borrowers.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Borrower> AddAsync(Borrower borrower)
    {
        _context.Borrowers.Add(borrower);
        await _context.SaveChangesAsync();
        return borrower;
    }

    public async Task<bool> UpdateAsync(int id, Borrower borrower)
    {
        var existing = await _context.Borrowers.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        existing.FirstName = borrower.FirstName;
        existing.LastName = borrower.LastName;
        existing.Email = borrower.Email;
        existing.PhoneNumber = borrower.PhoneNumber;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Borrowers.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        _context.Borrowers.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
