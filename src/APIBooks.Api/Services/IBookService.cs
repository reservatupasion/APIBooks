using APIBooks.Api.Domain;
using APIBooks.Api.Models;

namespace APIBooks.Api.Services;

public interface IBookService
{
    Task<IReadOnlyList<BookResponse>> GetAllAsync(string? author = null, BookStatus? status = null);

    Task<BookResponse?> GetByIdAsync(Guid id);

    Task<BookResponse> CreateAsync(BookCreateRequest request);

    Task<BookResponse?> UpdateAsync(Guid id, BookUpdateRequest request);
}
