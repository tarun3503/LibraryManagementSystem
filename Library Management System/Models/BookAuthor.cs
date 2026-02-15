namespace Library_Management_System.Models;

public class BookAuthor
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public string? Title { get; set; } 
    public string? AuthorName { get; set; } 
}
