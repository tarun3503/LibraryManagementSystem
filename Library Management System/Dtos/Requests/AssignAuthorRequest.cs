using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Dtos.Requests;

public class AssignAuthorRequest
{
    [Required]
    public int AuthorId { get; set; }
}
