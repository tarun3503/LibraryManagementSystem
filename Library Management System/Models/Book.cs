using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;

    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
