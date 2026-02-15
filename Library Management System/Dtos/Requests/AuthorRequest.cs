using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Dtos.Requests;

public class AuthorRequest
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
}
