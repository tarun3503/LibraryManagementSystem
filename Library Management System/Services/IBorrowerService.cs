using Library_Management_System.Models;

namespace Library_Management_System.Services;

public interface IBorrowerService
{
    Task<List<Borrower>> GetAllAsync();
    Task<Borrower?> GetByIdAsync(int id);
    Task<Borrower> AddAsync(Borrower borrower);
    Task<bool> UpdateAsync(int id, Borrower borrower);
    Task<bool> DeleteAsync(int id);
}
