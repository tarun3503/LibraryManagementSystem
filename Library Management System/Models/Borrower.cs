using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Models;

public class Borrower
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(25)]
    public string? PhoneNumber { get; set; }

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
