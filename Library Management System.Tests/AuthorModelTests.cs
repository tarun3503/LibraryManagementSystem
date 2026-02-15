using Library_Management_System.Models;
using Xunit;

namespace Library_Management_System.Tests;

public class AuthorModelTests
{
    [Fact]
    public void AuthorModel_AssignsProperties()
    {
        var author = new Author
        {
            FirstName = "Maya",
            LastName = "Angelou"
        };

        Assert.Equal("Maya", author.FirstName);
        Assert.Equal("Angelou", author.LastName);
    }
}
