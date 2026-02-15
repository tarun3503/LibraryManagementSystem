namespace Library_Management_System.Models;

public class Borrowing
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int BorrowerId { get; set; }
    public Borrower Borrower { get; set; } = null!;

    public DateTime BorrowedAt { get; set; }

    public DateTime? ReturnedAt { get; set; }

    public string? Title { get; set; } 
}
