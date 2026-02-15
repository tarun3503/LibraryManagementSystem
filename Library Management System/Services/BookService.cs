using Library_Management_System.Data;
using Library_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Management_System.Services;

public class BookService : IBookService
{
    private readonly LibraryDbContext _context;

    public BookService(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<List<Book>> GetAllAsync()
    {
        return await _context.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book?> AddAsync(Book book, IEnumerable<int> authorIds)
    {
        var authorIdList = authorIds.Distinct().ToList();
        var authors = await _context.Authors
            .Where(a => authorIdList.Contains(a.Id))
            .ToListAsync();

        if (authorIdList.Count != authors.Count)
        {
            return null;
        }

        foreach (var author in authors)
        {
            book.BookAuthors.Add(new BookAuthor {
                Author = author,
                Title = book.Title,
                AuthorName = $"{author.FirstName} {author.LastName}"
            });
        }

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(book.Id);
    }

    public async Task<bool> UpdateAsync(int id, Book book, IEnumerable<int> authorIds)
    {
        var existing = await _context.Books
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (existing is null)
        {
            return false;
        }

        var authorIdList = authorIds.Distinct().ToList();
        var authors = await _context.Authors
            .Where(a => authorIdList.Contains(a.Id))
            .ToListAsync();

        if (authorIdList.Count != authors.Count)
        {
            return false;
        }

        existing.Title = book.Title;

        existing.BookAuthors.Clear();
        foreach (var author in authors)
        {
            existing.BookAuthors.Add(new BookAuthor
            {
                BookId = existing.Id,
                AuthorId = author.Id,
                Title = book.Title,
                AuthorName = $"{author.FirstName} {author.LastName}"
            });
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Books.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        _context.Books.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignAuthorAsync(int bookId, int authorId)
    {
        var book = await _context.Books
            .Include(b => b.BookAuthors)
            .FirstOrDefaultAsync(b => b.Id == bookId);
        var author = await _context.Authors.FindAsync(authorId);

        if (book is null || author is null)
        {
            return false;
        }

        if (book.BookAuthors.Any(ba => ba.AuthorId == authorId))
        {
            return true;
        }

        book.BookAuthors.Add(new BookAuthor
        {
            BookId = bookId,
            AuthorId = authorId,
            Title = book.Title,
            AuthorName = $"{author.FirstName} {author.LastName}"
        });

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> BorrowAsync(int bookId, int borrowerId)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId);
        var borrower = await _context.Borrowers.FindAsync(borrowerId);

        if (book is null || borrower is null)
        {
            return false;
        }

        if (!book.IsAvailable)
        {
            return false;
        }

        book.IsAvailable = false;
        _context.Borrowings.Add(new Borrowing
        {
            BookId = bookId,
            BorrowerId = borrowerId,
            BorrowedAt = DateTime.UtcNow,
            Title = book.Title
        });

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReturnAsync(int bookId, int borrowerId)
    {
        var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId);
        if (book is null)
            return false;

        var borrowing = await _context.Borrowings
            .Where(b => b.BookId == bookId && b.BorrowerId == borrowerId && b.ReturnedAt == null)
            .OrderByDescending(b => b.BorrowedAt)
            .FirstOrDefaultAsync();
        if (borrowing is null)
            return false;

        borrowing.ReturnedAt = DateTime.UtcNow;
        book.IsAvailable = true;
        await _context.SaveChangesAsync();
        return true;
    }
}
