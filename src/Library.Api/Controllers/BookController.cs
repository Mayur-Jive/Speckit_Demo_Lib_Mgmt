using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Library.Api.Dto;
using Library.Application.Services;

namespace Library.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly ILogger<BookController> _logger;

    public BookController(IBookService bookService, ILogger<BookController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateBookRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var book = await _bookService.CreateAsync(request.Title, request.Author, request.TotalCopies, cancellationToken);
            var response = new BookResponse(book.Id, book.Title, book.Author, book.TotalCopies, book.CopiesAvailable);
            return CreatedAtAction(nameof(Get), new { id = book.Id }, response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid create request");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);
        if (book == null) return NotFound();
        return Ok(new BookResponse(book.Id, book.Title, book.Author, book.TotalCopies, book.CopiesAvailable));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBookRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var book = await _bookService.UpdateAsync(id, request.Title, request.Author, request.TotalCopies, cancellationToken);
            return Ok(new BookResponse(book.Id, book.Title, book.Author, book.TotalCopies, book.CopiesAvailable));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Update failed for book {BookId}", id);
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid update request for book {BookId}", id);
            return BadRequest(new { error = ex.Message });
        }
    }
}