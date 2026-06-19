using APIBooks.Api.Domain;
using APIBooks.Api.Models;
using APIBooks.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace APIBooks.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BookResponse>>> GetAll([FromQuery] string? author = null, [FromQuery] BookStatus? status = null)
    {
        var books = await service.GetAllAsync(author, status);
        return Ok(books);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BookResponse>> GetById(Guid id)
    {
        var book = await service.GetByIdAsync(id);
        return book is null ? NotFound() : Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult<BookResponse>> Create([FromBody] BookCreateRequest request)
    {
        var created = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<BookResponse>> Update(Guid id, [FromBody] BookUpdateRequest request)
    {
        if (IsEmptyPatch(request))
        {
            return BadRequest("At least one field must be supplied for patch.");
        }

        var updated = await service.UpdateAsync(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    private static bool IsEmptyPatch(BookUpdateRequest request) =>
        request.Title is null &&
        request.Author is null &&
        request.Description is null &&
        !request.Status.HasValue;
}
