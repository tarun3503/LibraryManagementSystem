using Library_Management_System.Dtos;
using Library_Management_System.Dtos.Requests;
using Library_Management_System.Models;
using Library_Management_System.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BookDto>>> GetAll()
    {
        var books = await _bookService.GetAllAsync();
        return Ok(books.Select(MapBook));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        return Ok(MapBook(book));
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(BookRequest request)
    {
        var book = new Book
        {
            Title = request.Title
        };

        var created = await _bookService.AddAsync(book, request.AuthorIds);
        if (created is null)
        {
            return BadRequest(new { message = "One or more authors were not found." });
        }
        var dto = MapBook(created);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, new { message = $"Book '{created.Title}' created successfully.", book = dto });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookRequest request)
    {
        var book = new Book
        {
            Title = request.Title
        };

        var updated = await _bookService.UpdateAsync(id, book, request.AuthorIds);
        if (!updated)
        {
            return BadRequest(new { message = "Unable to update book. Verify book and authors exist." });
        }

        return Ok(new { message = "Book updated successfully." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _bookService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = "Book not found." });
        }

        return Ok(new { message = "Book deleted successfully." });
    }

    [HttpPost("{id:int}/authors")]
    public async Task<IActionResult> AssignAuthor(int id, AssignAuthorRequest request)
    {
        var assigned = await _bookService.AssignAuthorAsync(id, request.AuthorId);
        if (!assigned)
        {
            return BadRequest(new { message = "Unable to assign author. Verify book and author exist." });
        }

        // Fetch book and author for message
        var book = await _bookService.GetByIdAsync(id);
        var authorName = "";
        if (book != null)
        {
            var author = book.BookAuthors.FirstOrDefault(ba => ba.AuthorId == request.AuthorId)?.Author;
            authorName = author != null ? $"{author.FirstName} {author.LastName}" : $"ID {request.AuthorId}";
        }
        var bookTitle = book?.Title ?? $"ID {id}";

        return Ok(new { message = $"Author '{authorName}' assigned to book '{bookTitle}' successfully." });
    }

    [HttpPost("{id:int}/borrow")]
    public async Task<IActionResult> Borrow(int id, BorrowBookRequest request)
    {
        var borrowed = await _bookService.BorrowAsync(id, request.BorrowerId);
        if (!borrowed)
        {
            return BadRequest(new { message = "Unable to borrow book. Check availability and borrower." });
        }

        return Ok(new { message = "Book borrowed successfully." });
    }

    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id, BorrowBookRequest request)
    {
        var returned = await _bookService.ReturnAsync(id, request.BorrowerId);
        if (!returned)
        {
            return BadRequest(new { message = "Unable to return book. Check if it is borrowed and not already returned." });
        }
        return Ok(new { message = "Book returned successfully and is now available for others." });
    }

    private static BookDto MapBook(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            IsAvailable = book.IsAvailable,
            Authors = book.BookAuthors.Select(ba => new AuthorDto
            {
                Id = ba.Author.Id,
                FirstName = ba.Author.FirstName,
                LastName = ba.Author.LastName
            }).ToList()
        };
    }
}
