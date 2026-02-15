using System.ComponentModel.DataAnnotations;

namespace Library_Management_System.Dtos.Requests;

public class BorrowBookRequest
{
    [Required]
    public int BorrowerId { get; set; }
}
