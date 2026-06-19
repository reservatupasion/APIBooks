using APIBooks.Api.Domain;
using APIBooks.Api.Models;
using APIBooks.Api.Repositories;

namespace APIBooks.Api.Services;

public class BookService(IBookRepository repository) : IBookService
{
    public async Task<IReadOnlyList<BookResponse>> GetAllAsync(string? author = null, BookStatus? status = null)
    {
        var normalizedAuthor = string.IsNullOrWhiteSpace(author) ? null : author.Trim();
        var books = await repository.GetAllAsync(normalizedAuthor, status);
        return books.Select(MapResponse).ToList();
    }

    public async Task<BookResponse?> GetByIdAsync(Guid id)
    {
        var book = await repository.GetByIdAsync(id);
        return book is null ? null : MapResponse(book);
    }

    public async Task<BookResponse> CreateAsync(BookCreateRequest request)
    {
        var status = request.Status ?? throw new ArgumentException("Status is required.", nameof(request));

        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Author = request.Author.Trim(),
            Description = request.Description.Trim(),
            Status = status
        };

        var created = await repository.AddAsync(book);
        return MapResponse(created);
    }

    public async Task<BookResponse?> UpdateAsync(Guid id, BookUpdateRequest request)
    {
        var current = await repository.GetByIdAsync(id);
        if (current is null)
        {
            return null;
        }

        if (request.Title is not null)
        {
            current.Title = request.Title.Trim();
        }

        if (request.Author is not null)
        {
            current.Author = request.Author.Trim();
        }

        if (request.Description is not null)
        {
            current.Description = request.Description.Trim();
        }

        if (request.Status.HasValue)
        {
            current.Status = request.Status.Value;
        }

        var updated = await repository.UpdateAsync(current);
        return MapResponse(updated);
    }

    private static BookResponse MapResponse(Book book) =>
        new()
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Description = book.Description,
            Status = book.Status,
            StatusText = book.Status.ToString()
        };
}
