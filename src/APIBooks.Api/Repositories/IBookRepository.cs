using APIBooks.Api.Domain;

namespace APIBooks.Api.Repositories;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync(string? author = null, BookStatus? status = null);

    Task<Book?> GetByIdAsync(Guid id);

    Task<Book> AddAsync(Book book);

    Task<Book> UpdateAsync(Book book);
}
