using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Dtos.Requests;

public class BookRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public List<int> AuthorIds { get; set; } = new();
}
