using APIBooks.Api.Controllers;
using APIBooks.Api.Domain;
using APIBooks.Api.Models;
using APIBooks.Api.Repositories;
using APIBooks.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace APIBooks.Api.Tests;

public class BooksControllerTests
{
    private static BooksController CreateController(Mock<IBookRepository> repositoryMock)
    {
        var service = new BookService(repositoryMock.Object);
        return new BooksController(service);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithBooks()
    {
        var repositoryMock = new Mock<IBookRepository>();
        repositoryMock.Setup(repository => repository.GetAllAsync(null, null)).ReturnsAsync(
            new List<Book>
            {
                new Book
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Title = "Book One",
                    Author = "Author One",
                    Description = "Description One",
                    Status = BookStatus.Available
                }
            });

        var controller = CreateController(repositoryMock);

        var result = await controller.GetAll();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var books = Assert.IsAssignableFrom<IReadOnlyList<BookResponse>>(okResult.Value);
        Assert.Single(books);
        Assert.Equal("Book One", books[0].Title);
        Assert.Equal("Available", books[0].StatusText);
    }

    [Fact]
    public async Task GetAll_ReturnsFilteredBooks_WhenAuthorAndStatusAreProvided()
    {
        var repositoryMock = new Mock<IBookRepository>();
        repositoryMock.Setup(repository => repository.GetAllAsync("Robert C. Martin", BookStatus.Available)).ReturnsAsync(
            new List<Book>
            {
                new Book
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Description = "Description Four",
                    Status = BookStatus.Available
                }
            });

        var controller = CreateController(repositoryMock);

        var result = await controller.GetAll("Robert C. Martin", BookStatus.Available);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var books = Assert.IsAssignableFrom<IReadOnlyList<BookResponse>>(okResult.Value);
        Assert.Single(books);
        Assert.Equal("Robert C. Martin", books[0].Author);
        Assert.Equal("Available", books[0].StatusText);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenBookExists()
    {
        var bookId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var repositoryMock = new Mock<IBookRepository>();
        repositoryMock.Setup(repository => repository.GetByIdAsync(bookId)).ReturnsAsync(new Book
        {
            Id = bookId,
            Title = "Book Two",
            Author = "Author Two",
            Description = "Description Two",
            Status = BookStatus.Draft
        });

        var controller = CreateController(repositoryMock);

        var result = await controller.GetById(bookId);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var book = Assert.IsType<BookResponse>(okResult.Value);
        Assert.Equal(bookId, book.Id);
        Assert.Equal("Draft", book.StatusText);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction_WithMappedBook()
    {
        var repositoryMock = new Mock<IBookRepository>();
        repositoryMock.Setup(repository => repository.AddAsync(It.IsAny<Book>()))
            .ReturnsAsync((Book book) => book);

        var controller = CreateController(repositoryMock);
        var request = new BookCreateRequest
        {
            Title = "Book Three",
            Author = "Author Three",
            Description = "Description Three",
            Status = BookStatus.Archived
        };

        var result = await controller.Create(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var book = Assert.IsType<BookResponse>(createdResult.Value);
        Assert.Equal("Book Three", book.Title);
        Assert.Equal("Archived", book.StatusText);
    }

    [Fact]
    public async Task Update_ReturnsOk_WhenBookExists()
    {
        var bookId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var repositoryMock = new Mock<IBookRepository>();
        repositoryMock.Setup(repository => repository.GetByIdAsync(bookId)).ReturnsAsync(new Book
        {
            Id = bookId,
            Title = "Old Title",
            Author = "Old Author",
            Description = "Old Description",
            Status = BookStatus.Draft
        });
        repositoryMock.Setup(repository => repository.UpdateAsync(It.IsAny<Book>()))
            .ReturnsAsync((Book book) => book);

        var controller = CreateController(repositoryMock);

        var result = await controller.Update(bookId, new BookUpdateRequest
        {
            Title = "New Title",
            Status = BookStatus.Available
        });

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var book = Assert.IsType<BookResponse>(okResult.Value);
        Assert.Equal("New Title", book.Title);
        Assert.Equal("Available", book.StatusText);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenBookDoesNotExist()
    {
        var repositoryMock = new Mock<IBookRepository>();
        repositoryMock.Setup(repository => repository.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Book?)null);

        var controller = CreateController(repositoryMock);

        var result = await controller.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result.Result);
    }
}
