using Library_Management_System.Dtos;
using Library_Management_System.Dtos.Requests;
using Library_Management_System.Models;
using Library_Management_System.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library_Management_System.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpGet]
    public async Task<ActionResult<List<AuthorDto>>> GetAll()
    {
        var authors = await _authorService.GetAllAsync();
        return Ok(authors.Select(MapAuthor));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetById(int id)
    {
        var author = await _authorService.GetByIdAsync(id);
        if (author is null)
        {
            return NotFound();
        }

        return Ok(MapAuthor(author));
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create(AuthorRequest request)
    {
        var author = new Author
        {
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var created = await _authorService.AddAsync(author);
        var dto = MapAuthor(created);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, new { message = $"Author '{created.FirstName} {created.LastName}' created successfully.", author = dto });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorRequest request)
    {
        var author = new Author
        {
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var updated = await _authorService.UpdateAsync(id, author);
        if (!updated)
        {
            return NotFound(new { message = "Author not found." });
        }

        return Ok(new { message = $"Author '{author.FirstName} {author.LastName}' updated successfully." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _authorService.GetByIdAsync(id);
        var deleted = await _authorService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new { message = "Author not found." });
        }
        var authorName = author != null ? $"{author.FirstName} {author.LastName}" : $"ID {id}";
        return Ok(new { message = $"Author '{authorName}' deleted successfully." });
    }

    private static AuthorDto MapAuthor(Author author)
    {
        return new AuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };
    }
}
