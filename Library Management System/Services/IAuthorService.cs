using Library_Management_System.Models;

namespace Library_Management_System.Services;

public interface IAuthorService
{
    Task<List<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);
    Task<Author> AddAsync(Author author);
    Task<bool> UpdateAsync(int id, Author author);
    Task<bool> DeleteAsync(int id);
}
