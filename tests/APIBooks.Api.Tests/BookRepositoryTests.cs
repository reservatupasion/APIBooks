using APIBooks.Api.Data;
using APIBooks.Api.Domain;
using APIBooks.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace APIBooks.Api.Tests;

public class BookRepositoryTests
{
    private static BooksDbContext CreateContext(string databaseName)
    {
        var options = new DbContextOptionsBuilder<BooksDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        return new BooksDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsNoBooks_WhenAuthorDoesNotMatch()
    {
        await using var context = CreateContext(Guid.NewGuid().ToString());
        context.Books.Add(new Book
        {
            Id = Guid.NewGuid(),
            Title = "You don't know JS",
            Author = "Kyle Simpson",
            Description = "Javascript book with the main concepts of JS",
            Status = BookStatus.Available
        });
        await context.SaveChangesAsync();

        var repository = new BookRepository(context);

        var books = await repository.GetAllAsync("Kyle Sims", null);

        Assert.Empty(books);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOneBook_WhenAuthorAndStatusMatch()
    {
        await using var context = CreateContext(Guid.NewGuid().ToString());
        context.Books.AddRange(
            new Book
            {
                Id = Guid.NewGuid(),
                Title = "You don't know JS",
                Author = "Kyle Simpson",
                Description = "Javascript book with the main concepts of JS",
                Status = BookStatus.Available
            },
            new Book
            {
                Id = Guid.NewGuid(),
                Title = "Other Book",
                Author = "Another Author",
                Description = "Another description",
                Status = BookStatus.Draft
            });
        await context.SaveChangesAsync();

        var repository = new BookRepository(context);

        var books = await repository.GetAllAsync("Kyle Simpson", BookStatus.Available);

        Assert.Single(books);
        Assert.Equal("Kyle Simpson", books[0].Author);
        Assert.Equal(BookStatus.Available, books[0].Status);
    }
}
