using APIBooks.Api.Domain;

namespace APIBooks.Api.Models;

public class BookResponse
{
    public Guid Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Author { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public BookStatus Status { get; init; }

    public string StatusText { get; init; } = string.Empty;
}
