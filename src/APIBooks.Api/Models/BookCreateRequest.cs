using APIBooks.Api.Domain;
using System.ComponentModel.DataAnnotations;

namespace APIBooks.Api.Models;

public class BookCreateRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public BookStatus? Status { get; set; }
}
