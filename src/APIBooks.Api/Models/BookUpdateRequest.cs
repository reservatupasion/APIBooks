using APIBooks.Api.Domain;
using System.ComponentModel.DataAnnotations;

namespace APIBooks.Api.Models;

public class BookUpdateRequest
{
    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(200)]
    public string? Author { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public BookStatus? Status { get; set; }
}
