using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Dtos.Requests;

public class BorrowerRequest
{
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
}
