namespace Library_Management_System.Dtos;

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public List<AuthorDto> Authors { get; set; } = new();
}
