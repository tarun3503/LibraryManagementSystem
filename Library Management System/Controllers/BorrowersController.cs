using Library_Management_System.Dtos;
using Library_Management_System.Dtos.Requests;
using Library_Management_System.Models;
using Library_Management_System.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers;

[ApiController]
[Route("api/borrowers")]
public class BorrowersController : ControllerBase
{
    private readonly IBorrowerService _borrowerService;

    public BorrowersController(IBorrowerService borrowerService)
    {
        _borrowerService = borrowerService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BorrowerDto>>> GetAll()
    {
        var borrowers = await _borrowerService.GetAllAsync();
        return Ok(borrowers.Select(MapBorrower));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BorrowerDto>> GetById(int id)
    {
        var borrower = await _borrowerService.GetByIdAsync(id);
        if (borrower is null)
        {
            return NotFound();
        }

        return Ok(MapBorrower(borrower));
    }

    [HttpPost]
    public async Task<ActionResult<BorrowerDto>> Create(BorrowerRequest request)
    {
        var borrower = new Borrower
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        var created = await _borrowerService.AddAsync(borrower);
        var dto = MapBorrower(created);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, new { message = $"Borrower '{created.FirstName} {created.LastName}' created successfully.", borrower = dto });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BorrowerRequest request)
    {
        var borrower = new Borrower
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber
        };

        var updated = await _borrowerService.UpdateAsync(id, borrower);
        if (!updated)
        {
            return NotFound(new { message = "Borrower not found." });
        }

        return Ok(new { message = $"Borrower '{borrower.FirstName} {borrower.LastName}' updated successfully." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var borrower = await _borrowerService.GetByIdAsync(id);
        var deleted = await _borrowerService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = "Borrower not found." });
        }
        var borrowerName = borrower != null ? $"{borrower.FirstName} {borrower.LastName}" : $"ID {id}";
        return Ok(new { message = $"Borrower '{borrowerName}' deleted successfully." });
    }

    private static BorrowerDto MapBorrower(Borrower borrower)
    {
        return new BorrowerDto
        {
            Id = borrower.Id,
            FirstName = borrower.FirstName,
            LastName = borrower.LastName,
            Email = borrower.Email,
            PhoneNumber = borrower.PhoneNumber
        };
    }
}
