using APIBooks.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace APIBooks.Api.Data;

public class BooksDbContext(DbContextOptions<BooksDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
}
