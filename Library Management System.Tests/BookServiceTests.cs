using Library_Management_System.Data;
using Library_Management_System.Models;
using Library_Management_System.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Library_Management_System.Tests;

public class BookServiceTests
{
    [Fact]
    public async Task AddBook_IncreasesCount()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new LibraryDbContext(options);
        var author = new Author { FirstName = "Toni", LastName = "Morrison" };
        context.Authors.Add(author);
        await context.SaveChangesAsync();

        var service = new BookService(context);
        var book = new Book { Title = "Beloved" };

        var created = await service.AddAsync(book, new[] { author.Id });
        var count = await context.Books.CountAsync();

        Assert.NotNull(created);
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task UpdateBook_ChangesTitleAndAuthors()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new LibraryDbContext(options);
        var author1 = new Author { FirstName = "Toni", LastName = "Morrison" };
        var author2 = new Author { FirstName = "James", LastName = "Baldwin" };
        context.Authors.AddRange(author1, author2);
        await context.SaveChangesAsync();

        var service = new BookService(context);
        var book = new Book { Title = "Original" };
        var created = await service.AddAsync(book, new[] { author1.Id });

        var updated = await service.UpdateAsync(created!.Id, new Book { Title = "Updated" }, new[] { author2.Id });
        var reloaded = await service.GetByIdAsync(created.Id);

        Assert.True(updated);
        Assert.NotNull(reloaded);
        Assert.Equal("Updated", reloaded!.Title);
        Assert.Single(reloaded.BookAuthors);
        Assert.Equal(author2.Id, reloaded.BookAuthors.First().AuthorId);
    }

    [Fact]
    public async Task AssignAuthor_AddsAuthorToBook()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new LibraryDbContext(options);
        var author1 = new Author { FirstName = "Toni", LastName = "Morrison" };
        var author2 = new Author { FirstName = "James", LastName = "Baldwin" };
        context.Authors.AddRange(author1, author2);
        await context.SaveChangesAsync();

        var service = new BookService(context);
        var book = new Book { Title = "Beloved" };
        var created = await service.AddAsync(book, new[] { author1.Id });

        var assigned = await service.AssignAuthorAsync(created!.Id, author2.Id);
        var reloaded = await service.GetByIdAsync(created.Id);

        Assert.True(assigned);
        Assert.NotNull(reloaded);
        Assert.Equal(2, reloaded!.BookAuthors.Count);
    }

    [Fact]
    public async Task BorrowBook_MarksUnavailable()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new LibraryDbContext(options);
        var author = new Author { FirstName = "Toni", LastName = "Morrison" };
        var borrower = new Borrower { FirstName = "Sam", LastName = "Reader", Email = "sam@example.com" };
        context.Authors.Add(author);
        context.Borrowers.Add(borrower);
        await context.SaveChangesAsync();

        var service = new BookService(context);
        var book = new Book { Title = "Beloved" };
        var created = await service.AddAsync(book, new[] { author.Id });

        var borrowed = await service.BorrowAsync(created!.Id, borrower.Id);
        var reloaded = await service.GetByIdAsync(created.Id);
        var borrowingCount = await context.Borrowings.CountAsync();

        Assert.True(borrowed);
        Assert.NotNull(reloaded);
        Assert.False(reloaded!.IsAvailable);
        Assert.Equal(1, borrowingCount);
    }
}
