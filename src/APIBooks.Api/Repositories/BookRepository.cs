using APIBooks.Api.Data;
using APIBooks.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace APIBooks.Api.Repositories;

public class BookRepository(BooksDbContext context) : IBookRepository
{
    public Task<List<Book>> GetAllAsync(string? author = null, BookStatus? status = null)
    {
        var query = context.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(author))
        {
            var normalizedAuthor = author.Trim();
            query = query.Where(book => book.Author == normalizedAuthor);
        }

        if (status.HasValue)
        {
            query = query.Where(book => book.Status == status.Value);
        }

        return query.OrderBy(book => book.Title).ToListAsync();
    }

    public Task<Book?> GetByIdAsync(Guid id) =>
        context.Books.AsNoTracking().FirstOrDefaultAsync(book => book.Id == id);

    public async Task<Book> AddAsync(Book book)
    {
        if (book.Id == Guid.Empty)
        {
            book.Id = Guid.NewGuid();
        }

        context.Books.Add(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task<Book> UpdateAsync(Book book)
    {
        context.Books.Update(book);
        await context.SaveChangesAsync();
        return book;
    }
}
