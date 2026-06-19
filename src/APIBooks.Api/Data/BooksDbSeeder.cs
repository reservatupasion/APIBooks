using APIBooks.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace APIBooks.Api.Data;

public static class BooksDbSeeder
{
    public static async Task SeedAsync(BooksDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Books.AnyAsync())
        {
            return;
        }

        context.Books.Add(new Book
        {
            Id = Guid.Parse("cddd5634-d5c8-45da-b5d5-89b991bd30cc"),
            Title = "You don't know JS",
            Author = "Kyle Simpson",
            Description = "Javascript book with the main concepts of JS",
            Status = BookStatus.Available
        });

        await context.SaveChangesAsync();
    }
}
