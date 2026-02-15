using Library_Management_System.Models;

namespace Library_Management_System.Services;

public interface IBookService
{
    Task<List<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> AddAsync(Book book, IEnumerable<int> authorIds);
    Task<bool> UpdateAsync(int id, Book book, IEnumerable<int> authorIds);
    Task<bool> DeleteAsync(int id);
    Task<bool> AssignAuthorAsync(int bookId, int authorId);
    Task<bool> BorrowAsync(int bookId, int borrowerId);
    Task<bool> ReturnAsync(int bookId, int borrowerId);
}
